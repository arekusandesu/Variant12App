# План разработки: Windows Forms «Трекер полива растений»

## 0. Исходные условия среды (проверено)

| Параметр | Значение |
|---|---|
| SDK | .NET 10.0.401 (`C:\Program Files\dotnet\sdk`) |
| `dotnet-ef` | 10.0.16 (global tool) |
| Репозиторий | `D:\LABS\Variant12App`, ветка `main`, один коммит `chore: add gitignore` |
| `.gitignore` | уже содержит `bin/`, `obj/`, `*.db`, `*.db-shm`, `*.db-wal` — менять не нужно |

**Выбор стека:** `net10.0-windows` + EF Core 10, т.к. установлен только SDK 10 и `dotnet-ef` 10.
`.NET 9 / EF Core 9` не используется (SDK 9 в системе нет).

**Правило версий (жёсткое):** мажорные версии `Microsoft.EntityFrameworkCore.Sqlite`,
`Microsoft.EntityFrameworkCore.Design` и `dotnet-ef` совпадают — все `10.0.x`.
Версия не угадывается: перед установкой выполнить
`dotnet package search Microsoft.EntityFrameworkCore.Sqlite --exact-match --format json`,
взять найденную `10.0.x`, пакеты ставить с `--version <та же>`, а инструмент при расхождении —
`dotnet tool update --global dotnet-ef --version <та же>`. Версии пакетов фиксируются явно.

## 1. Архитектура и файловая структура

```
PlantWateringTracker.sln
src/PlantWateringTracker/PlantWateringTracker.csproj   (net10.0-windows, UseWindowsForms)
├── Program.cs                     // ApplicationConfiguration.Initialize(); Migrate(); Application.Run(new MainForm())
├── Data/
│   ├── Plant.cs                   // сущность
│   ├── AppDbContext.cs            // DbContext + SQLite
│   ├── AppDbContextFactory.cs     // IDesignTimeDbContextFactory (нужен для dotnet-ef)
│   └── Migrations/                // InitialCreate (генерируется CLI)
├── Services/PlantRepository.cs    // CRUD через LINQ/DbContext, БЕЗ SQL-строк
├── Controls/PlantCard.cs          // UserControl + события
├── Forms/
│   ├── MainForm.cs                // FlowLayoutPanel, кнопка «Добавить»
│   └── PlantEditForm.cs           // одна форма на добавление И редактирование
└── plants.db                      // создаётся миграцией, в git не попадает
```

### 1.1 Модель данных (`Data/Plant.cs`)

| Поле | Тип | Ограничения |
|---|---|---|
| `Id` | `int` | PK, identity |
| `PlantName` | `string` | обязательное, max 100, `IsRequired()` |
| `RoomLocation` | `string` | обязательное, max 100 |
| `LastWatered` | `DateTime` | дата последнего полива (только дата, без времени) |
| `NeedsWater` | `bool` | «пора полить»; хранимое поле, меняется кнопкой на карточке и в форме редактирования |

Навигационных свойств и DbSet-связей нет — одна таблица `Plants`.

### 1.2 Контекст (`Data/AppDbContext.cs`)

- `DbSet<Plant> Plants`.
- Строка подключения: `Data Source=plants.db` рядом с exe (`AppContext.BaseDirectory`),
  вынесена в константу/`OnConfiguring`.
- `AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>` — обязателен, иначе
  `dotnet ef` пытается поднять WinForms-приложение при генерации миграции.
- Схема БД создаётся только миграциями: в `Program.cs` перед `Application.Run` —
  `using var db = new AppDbContext(); db.Database.Migrate();`
  (`EnsureCreated()` не используется).

### 1.3 PlantCard (`Controls/PlantCard.cs`)

- `UserControl`, фиксированная высота ~90 px, `BorderStyle.FixedSingle`, ширина = ширине `FlowLayoutPanel`.
- Отображение: `PlantName` (жирным), `RoomLocation`, `LastWatered` (`dd.MM.yyyy`), индикатор статуса
  (цвет/текст «Пора полить» / «Полито»).
- Кнопки: «Редактировать», «Удалить», «Полито / Пора полить» (toggle).
- Свойство `Plant Plant { get; }` + `Bind(Plant plant)` для привязки.
- События (карточка ничего не знает о БД и форме):
  ```csharp
  event EventHandler<PlantEventArgs>? EditRequested;
  event EventHandler<PlantEventArgs>? DeleteRequested;
  event EventHandler<PlantEventArgs>? StatusToggleRequested;
  ```
  `PlantEventArgs : EventArgs` с `Plant Plant`; карточка только поднимает событие.

### 1.4 MainForm

- `FlowLayoutPanel` `Dock = Fill`, `AutoScroll = true`, `FlowDirection = TopDown`, `WrapContents = false`.
- Верхняя `Panel` с кнопкой «Добавить растение».
- Подписка на события всех карточек при `ReloadCards()`; после любой операции — перечитать
  список из БД (`AsNoTracking`, сортировка: сначала `NeedsWater == true`, затем по имени).
- Удаление: `MessageBox.Show(..., MessageBoxButtons.YesNo, MessageBoxIcon.Warning)`.
- Переключение статуса: обновить `NeedsWater`, `SaveChanges()`, перерисовать карточку.

### 1.5 PlantEditForm

- Поля: `TextBox` имя, `TextBox` комната, `DateTimePicker` (дата полива, `Format = Short`),
  `CheckBox` «Пора полить», кнопки OK/Cancel (`AcceptButton`/`CancelButton`).
- Режим задаётся конструктором: `PlantEditForm()` — добавление, `PlantEditForm(Plant plant)` — правка
  (заполнение полей, возврат значений через `Result`/свойства).
- Валидация: пустые имя/комната, длина ≤ 100, `LastWatered` не в будущем; при ошибке — `ErrorProvider`,
  диалог не закрывается.

### 1.6 Запреты (контроль на каждом шаге)

- Нет `DataGridView` и любых грид-контролов.
- Нет `Microsoft.Data.Sqlite`-команд, `ExecuteSqlRaw`, `FromSqlRaw`, ручных `SELECT/INSERT/UPDATE/DELETE`.
- Весь доступ к данным — только `AppDbContext` + LINQ (`Where/OrderBy/Add/Remove/SaveChanges`).

---

## 2. Первая итерация: ровно 4 атомарных шага (4 коммита)

### Шаг 1 — Каркас решения + слой данных + миграция

**Коммит:** `chore: scaffold WinForms project with EF Core SQLite context and initial migration`

- `dotnet new sln -n PlantWateringTracker`; `dotnet new winforms -n PlantWateringTracker -o src/PlantWateringTracker -f net10.0-windows`;
  `dotnet sln add`; `dotnet new gitignore` не нужен — корневой уже есть.
- `dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version 10.0.x` и `...Design --version` (та же).
  Проверить совпадение с `dotnet-ef 10.0.16`.
- `Plant.cs`, `AppDbContext.cs` (с `OnModelCreating`: required, maxlength), `AppDbContextFactory.cs`.
- Миграция: `dotnet ef migrations add InitialCreate -p src/PlantWateringTracker -s src/PlantWateringTracker`
  → каталог `Data/Migrations`.
- `Program.cs`: `db.Database.Migrate()` перед запуском формы; стартовая форма — пустая `MainForm` (`FlowLayoutPanel` + кнопка, без логики).
- **Проверка:** `dotnet build` без предупреждений; `dotnet run` — окно открывается, `plants.db` создан,
  таблица `Plants` есть.

### Шаг 2 — Просмотр: PlantCard + FlowLayoutPanel

**Коммит:** `feat(ui): add PlantCard user control and read-only plant list on main form`

- `PlantEventArgs`, `PlantCard` (отрисовка + объявленные события, обработчики ещё пустые/не подписаны).
- `PlantRepository.GetAll()` (LINQ, `AsNoTracking`, сортировка «пора полить» → имя).
- `MainForm.ReloadCards()`: очистка панели (`Dispose` старых карточек), создание карточек, `Bind`.
- Пустое состояние: надпись «Пока нет растений. Нажмите “Добавить”.».
- **Проверка:** данные, добавленные вручную через `sqlite`/тестовую миграцию, видны карточками;
  гридов и SQL-строк в коде нет.

### Шаг 3 — Добавление и редактирование через PlantEditForm

**Коммит:** `feat(crud): add create and edit plant dialog wired to PlantCard events`

- `PlantEditForm` (оба режима, валидация, `ErrorProvider`).
- `MainForm`: «Добавить» → `ShowDialog` → `Add` + `SaveChanges` → `ReloadCards`.
- `PlantCard.EditRequested` → подписка в `MainForm` → диалог в режиме правки → обновление сущности → `ReloadCards`.
- `PlantRepository.Add/Update` (EF-трекинг, без ручных SQL).
- **Проверка:** добавление новой карточки, правка имени/комнаты/даты/статуса — изменения видны сразу
  и сохраняются после перезапуска приложения; пустые поля блокируются.

### Шаг 4 — Удаление с подтверждением + статус полива

**Коммит:** `feat(crud): add delete with confirmation and watering status toggle`

- `PlantCard.DeleteRequested` → `MessageBox` Yes/No → `PlantRepository.Delete` → `ReloadCards`.
- `PlantCard.StatusToggleRequested` → инверсия `NeedsWater` → `SaveChanges` → обновление карточки.
- Итоговая проверка сценария: просмотр → добавление → правка → удаление («Нет» не удаляет, «Да» удаляет);
  `dotnet build` чистый; в коде отсутствуют `DataGridView`, `Microsoft.Data.Sqlite`, raw SQL.
- **Проверка:** после удаления карточка исчезает из панели и из БД; отмена подтверждения ничего не меняет.

---

## 3. Критерии готовности первой итерации

- [ ] `dotnet build` — успешно, без ошибок; предупреждений нет.
- [ ] БД создаётся миграцией при старте, файл `plants.db` в `.gitignore`.
- [ ] CRUD работает через EF Core/LINQ; UI обновляется после каждой операции.
- [ ] `PlantCard` взаимодействует с `MainForm` только через `event`.
- [ ] Ни `DataGridView`, ни прямых SQL-запросов/`Microsoft.Data.Sqlite` в коде нет.
- [ ] Версии `Sqlite` / `Design` / `dotnet-ef` — один мажор (`10.0.x`).
- [ ] В истории git ровно 4 коммита по шагам, каждый собирается независимо.

## 4. Риски и как их снимаем

| Риск | Решение |
|---|---|
| `dotnet ef` не находит контекст в WinForms-проекте | `IDesignTimeDbContextFactory<AppDbContext>` (шаг 1) |
| Расхождение версий пакетов и инструмента | фиксированные `--version` + проверка `dotnet ef --version` |
| Утечка контролов при перерисовке карточек | в `ReloadCards()` — `Controls.Clear()` + `Dispose()` |
| Правка сущности, отслеживаемой в другом контексте | короткоживущий `using var db = new AppDbContext()` на операцию |
| «Пора полить» рассинхронизирован с датой | статус — хранимое поле; правило «дата > 7 дней ⇒ `NeedsWater = true`» выносится в итерацию 2 |
