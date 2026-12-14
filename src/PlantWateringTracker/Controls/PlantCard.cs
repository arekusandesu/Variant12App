using PlantWateringTracker.Data;

namespace PlantWateringTracker.Controls;

/// <summary>
/// Карточка растения: показывает поля сущности и сообщает о действиях пользователя
/// через события. Сама карточка ничего не знает о базе данных и о главной форме.
/// </summary>
public class PlantCard : UserControl
{
    private static readonly Color NeedsWaterColor = Color.FromArgb(192, 57, 43);
    private static readonly Color WateredColor = Color.FromArgb(39, 128, 74);

    private readonly Font _titleFont;
    private readonly Label _nameLabel;
    private readonly Label _roomLabel;
    private readonly Label _lastWateredLabel;
    private readonly Label _statusLabel;
    private readonly Button _statusButton;

    private Plant? _plant;

    /// <summary>Пользователь нажал «Изменить».</summary>
    public event EventHandler<PlantEventArgs>? EditRequested;

    /// <summary>Пользователь нажал «Удалить».</summary>
    public event EventHandler<PlantEventArgs>? DeleteRequested;

    /// <summary>Пользователь переключил статус полива.</summary>
    public event EventHandler<PlantEventArgs>? StatusToggleRequested;

    public PlantCard()
    {
        _titleFont = new Font(Font, FontStyle.Bold);

        Name = nameof(PlantCard);
        Size = new Size(620, 125);
        MinimumSize = new Size(320, 118);
        Margin = new Padding(0, 0, 0, 8);
        Padding = new Padding(10);
        BackColor = SystemColors.Window;
        BorderStyle = BorderStyle.FixedSingle;

        _nameLabel = new Label
        {
            AutoSize = true,
            Font = _titleFont,
            Text = "Растение",
            Margin = new Padding(0, 0, 0, 6)
        };

        _roomLabel = new Label { AutoSize = true, Text = "Комната: —", Margin = new Padding(0) };
        _lastWateredLabel = new Label { AutoSize = true, Text = "Последний полив: —", Margin = new Padding(0, 4, 0, 0) };
        _statusLabel = new Label { AutoSize = true, Text = "Статус: —", Margin = new Padding(0, 6, 0, 0) };

        var editButton = CreateActionButton("Изменить");
        editButton.Click += (_, _) => OnEditRequested();

        var deleteButton = CreateActionButton("Удалить");
        deleteButton.Click += (_, _) => OnDeleteRequested();

        _statusButton = CreateActionButton("Полито");
        _statusButton.Click += (_, _) => OnStatusToggleRequested();

        var infoLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 4,
            Margin = new Padding(0)
        };
        for (var i = 0; i < 4; i++)
        {
            infoLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }

        infoLayout.Controls.Add(_nameLabel, 0, 0);
        infoLayout.Controls.Add(_roomLabel, 0, 1);
        infoLayout.Controls.Add(_lastWateredLabel, 0, 2);
        infoLayout.Controls.Add(_statusLabel, 0, 3);

        var actionsLayout = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(12, 0, 0, 0),
            WrapContents = false
        };
        actionsLayout.Controls.Add(editButton);
        actionsLayout.Controls.Add(_statusButton);
        actionsLayout.Controls.Add(deleteButton);

        var rootLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0)
        };
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        rootLayout.Controls.Add(infoLayout, 0, 0);
        rootLayout.Controls.Add(actionsLayout, 1, 0);

        Controls.Add(rootLayout);
    }

    /// <summary>Привязанное растение; до вызова <see cref="Bind"/> равно <c>null</c>.</summary>
    public Plant? Plant => _plant;

    /// <summary>Привязывает карточку к растению и обновляет отображаемые значения.</summary>
    public void Bind(Plant plant)
    {
        ArgumentNullException.ThrowIfNull(plant);

        _plant = plant;
        RefreshContent();
    }

    /// <summary>Перечитывает значения из привязанной сущности.</summary>
    public void RefreshContent()
    {
        if (_plant is null)
        {
            return;
        }

        _nameLabel.Text = _plant.PlantName;
        _roomLabel.Text = $"Комната: {_plant.RoomLocation}";
        _lastWateredLabel.Text = $"Последний полив: {_plant.LastWatered:dd.MM.yyyy}";

        _statusLabel.Text = _plant.NeedsWater ? "Статус: пора полить" : "Статус: полито";
        _statusLabel.ForeColor = _plant.NeedsWater ? NeedsWaterColor : WateredColor;
        _statusButton.Text = _plant.NeedsWater ? "Отметить политым" : "Пора полить";
    }

    protected virtual void OnEditRequested()
    {
        if (_plant is not null)
        {
            EditRequested?.Invoke(this, new PlantEventArgs(_plant));
        }
    }

    protected virtual void OnDeleteRequested()
    {
        if (_plant is not null)
        {
            DeleteRequested?.Invoke(this, new PlantEventArgs(_plant));
        }
    }

    protected virtual void OnStatusToggleRequested()
    {
        if (_plant is not null)
        {
            StatusToggleRequested?.Invoke(this, new PlantEventArgs(_plant));
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _titleFont.Dispose();
        }

        base.Dispose(disposing);
    }

    private Button CreateActionButton(string text) => new()
    {
        Text = text,
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        MinimumSize = new Size(150, 30),
        Margin = new Padding(0, 0, 0, 6)
    };
}
