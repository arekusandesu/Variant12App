# Трекер полива растений

**Вариант 12.** Учёт комнатных растений и напоминание о дате следующего полива.

Приложение позволяет вести список растений (название, комната, дата последнего полива),
видеть, каким растениям пора полить, и отмечать полив. Реализован базовый CRUD:
просмотр карточками, добавление, редактирование и удаление с подтверждением.

## Стек

- C#, Windows Forms, .NET 10 (`net10.0-windows`)
- Entity Framework Core 10 (Code First) + SQLite
- Пакеты `Microsoft.EntityFrameworkCore.Sqlite` и `Microsoft.EntityFrameworkCore.Design` версии `10.0.16`;
  инструмент `dotnet-ef` той же мажорной версии (`10.x`)
- Миграции EF Core, LINQ (без прямых SQL-запросов и без `DataGridView`)

## Структура проекта

```
PlantWateringTracker.slnx
src/PlantWateringTracker/
├── Program.cs                  // применение миграций и запуск MainForm
├── Data/
│   ├── Plant.cs                // сущность: Id, PlantName, RoomLocation, LastWatered, NeedsWater
│   ├── AppDbContext.cs         // DbContext, подключение к SQLite, конфигурация модели
│   └── AppDbContextFactory.cs  // IDesignTimeDbContextFactory для команд dotnet ef
├── Migrations/                 // InitialCreate и снапшот модели
├── Controls/
│   ├── PlantCard.cs            // UserControl карточки растения
│   └── PlantEventArgs.cs       // данные событий карточки
└── Forms/
    ├── MainForm.cs             // FlowLayoutPanel со списком карточек, CRUD
    └── PlantEditForm.cs        // диалог добавления/редактирования
```

Взаимодействие карточки и главной формы — только через события
`EditRequested`, `DeleteRequested`, `StatusToggleRequested`.

## Сборка и запуск

Восстановить пакеты и собрать:

```powershell
dotnet restore
dotnet build
```

Применить миграции к базе (из корня репозитория):

```powershell
dotnet ef database update --project src/PlantWateringTracker --startup-project src/PlantWateringTracker
```

Запустить приложение:

```powershell
dotnet run --project src/PlantWateringTracker
```

Миграции также применяются автоматически при старте приложения.

## База данных

SQLite-файл `plants.db` создаётся рядом с исполняемым файлом
(`src/PlantWateringTracker/bin/Debug/net10.0-windows/plants.db`) и исключён из Git
правилами `.gitignore` (`*.db`, `*.db-shm`, `*.db-wal`). В репозитории базы нет.

## Требования

- Windows
- .NET SDK 10
- `dotnet-ef` 10.x: `dotnet tool install --global dotnet-ef --version 10.0.16`
