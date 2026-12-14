using PlantWateringTracker.Data;

namespace PlantWateringTracker.Forms;

/// <summary>
/// Диалог добавления и редактирования растения.
/// Пустой конструктор — режим добавления, конструктор с сущностью — режим правки.
/// </summary>
public class PlantEditForm : Form
{
    private const int MaxTextLength = 100;

    private readonly TextBox _nameBox;
    private readonly TextBox _roomBox;
    private readonly DateTimePicker _lastWateredPicker;
    private readonly CheckBox _needsWaterCheck;
    private readonly ErrorProvider _errors;
    private readonly int _plantId;

    public PlantEditForm() : this(null)
    {
    }

    public PlantEditForm(Plant? plant)
    {
        _plantId = plant?.Id ?? 0;
        _errors = new ErrorProvider { BlinkStyle = ErrorBlinkStyle.NeverBlink };

        Text = plant is null ? "Добавление растения" : "Редактирование растения";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(420, 260);
        Font = new Font("Segoe UI", 9F);

        _nameBox = new TextBox
        {
            MaxLength = MaxTextLength,
            Dock = DockStyle.Fill,
            Text = plant?.PlantName ?? string.Empty
        };

        _roomBox = new TextBox
        {
            MaxLength = MaxTextLength,
            Dock = DockStyle.Fill,
            Text = plant?.RoomLocation ?? string.Empty
        };

        _lastWateredPicker = new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            Dock = DockStyle.Fill,
            Value = plant?.LastWatered ?? DateTime.Today
        };

        _needsWaterCheck = new CheckBox
        {
            Text = "Пора полить",
            AutoSize = true,
            Checked = plant?.NeedsWater ?? false
        };

        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 4,
            Padding = new Padding(16, 16, 16, 8)
        };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        for (var i = 0; i < 4; i++)
        {
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        }

        fields.Controls.Add(CreateCaption("Растение:"), 0, 0);
        fields.Controls.Add(_nameBox, 1, 0);
        fields.Controls.Add(CreateCaption("Комната:"), 0, 1);
        fields.Controls.Add(_roomBox, 1, 1);
        fields.Controls.Add(CreateCaption("Дата полива:"), 0, 2);
        fields.Controls.Add(_lastWateredPicker, 1, 2);
        fields.Controls.Add(CreateCaption("Статус:"), 0, 3);
        fields.Controls.Add(_needsWaterCheck, 1, 3);

        var okButton = new Button
        {
            Text = "Сохранить",
            DialogResult = DialogResult.None,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(96, 30),
            Margin = new Padding(8, 0, 0, 0)
        };
        okButton.Click += OnSaveClick;

        var cancelButton = new Button
        {
            Text = "Отмена",
            DialogResult = DialogResult.Cancel,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(96, 30),
            Margin = new Padding(8, 0, 0, 0)
        };

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(16, 4, 16, 12)
        };
        buttons.Controls.Add(cancelButton);
        buttons.Controls.Add(okButton);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.Controls.Add(fields, 0, 0);
        root.Controls.Add(buttons, 0, 1);

        Controls.Add(root);
        AcceptButton = okButton;
        CancelButton = cancelButton;
        _errors.ContainerControl = this;

        ActiveControl = _nameBox;
    }

    /// <summary>Заполняется только после нажатия «Сохранить» и успешной валидации.</summary>
    public Plant? Result { get; private set; }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _errors.Dispose();
        }

        base.Dispose(disposing);
    }

    private static Label CreateCaption(string text) => new()
    {
        Text = text,
        AutoSize = true,
        Anchor = AnchorStyles.Left,
        Margin = new Padding(0, 6, 8, 0)
    };

    private void OnSaveClick(object? sender, EventArgs e)
    {
        if (!ValidateInput())
        {
            DialogResult = DialogResult.None;
            return;
        }

        Result = new Plant
        {
            Id = _plantId,
            PlantName = _nameBox.Text.Trim(),
            RoomLocation = _roomBox.Text.Trim(),
            LastWatered = _lastWateredPicker.Value.Date,
            NeedsWater = _needsWaterCheck.Checked
        };

        DialogResult = DialogResult.OK;
    }

    private bool ValidateInput()
    {
        _errors.Clear();
        var isValid = true;

        var name = _nameBox.Text.Trim();
        if (name.Length == 0)
        {
            _errors.SetError(_nameBox, "Укажите название растения.");
            isValid = false;
        }
        else if (name.Length > MaxTextLength)
        {
            _errors.SetError(_nameBox, $"Не более {MaxTextLength} символов.");
            isValid = false;
        }

        var room = _roomBox.Text.Trim();
        if (room.Length == 0)
        {
            _errors.SetError(_roomBox, "Укажите комнату.");
            isValid = false;
        }
        else if (room.Length > MaxTextLength)
        {
            _errors.SetError(_roomBox, $"Не более {MaxTextLength} символов.");
            isValid = false;
        }

        if (_lastWateredPicker.Value.Date > DateTime.Today)
        {
            _errors.SetError(_lastWateredPicker, "Дата полива не может быть в будущем.");
            isValid = false;
        }

        return isValid;
    }
}
