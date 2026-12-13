using Microsoft.EntityFrameworkCore;
using PlantWateringTracker.Controls;
using PlantWateringTracker.Data;

namespace PlantWateringTracker.Forms;

/// <summary>
/// Главное окно: список растений карточками в <see cref="FlowLayoutPanel"/>.
/// Все операции с БД выполняются здесь, карточки только сообщают о намерениях.
/// </summary>
public class MainForm : Form
{
    private readonly FlowLayoutPanel _cardsPanel;
    private readonly Label _emptyLabel;

    public MainForm()
    {
        Text = "Трекер полива растений";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(900, 620);
        MinimumSize = new Size(640, 460);
        Font = new Font("Segoe UI", 9F);

        _emptyLabel = new Label
        {
            AutoSize = true,
            Text = "Пока нет растений. Нажмите «Добавить растение».",
            ForeColor = SystemColors.GrayText,
            Margin = new Padding(6, 16, 0, 0)
        };

        var titleLabel = new Label
        {
            Text = "Мои растения",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0)
        };

        var addButton = new Button
        {
            Text = "Добавить растение",
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(160, 32),
            Anchor = AnchorStyles.Right,
            Margin = new Padding(8, 0, 0, 0)
        };
        addButton.Click += OnAddClick;

        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(16, 10, 16, 10),
            BackColor = Color.White,
            AutoSize = true
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.Controls.Add(titleLabel, 0, 0);
        header.Controls.Add(addButton, 1, 0);

        _cardsPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(12),
            BackColor = Color.FromArgb(243, 245, 247)
        };
        _cardsPanel.ClientSizeChanged += (_, _) => AdjustCardWidths();

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.Controls.Add(header, 0, 0);
        root.Controls.Add(_cardsPanel, 0, 1);

        Controls.Add(root);

        LoadPlants();
    }

    private void LoadPlants()
    {
        List<Plant> plants;
        using (var db = new AppDbContext())
        {
            plants = db.Plants
                .AsNoTracking()
                .OrderByDescending(p => p.NeedsWater)
                .ThenBy(p => p.PlantName)
                .ToList();
        }

        _cardsPanel.SuspendLayout();
        foreach (var card in _cardsPanel.Controls.OfType<PlantCard>().ToList())
        {
            card.EditRequested -= OnCardEditRequested;
            card.DeleteRequested -= OnCardDeleteRequested;
            card.StatusToggleRequested -= OnCardStatusToggleRequested;
            card.Dispose();
        }

        _cardsPanel.Controls.Clear();

        if (plants.Count == 0)
        {
            _cardsPanel.Controls.Add(_emptyLabel);
        }
        else
        {
            foreach (var plant in plants)
            {
                var card = new PlantCard();
                card.Bind(plant);
                card.EditRequested += OnCardEditRequested;
                card.DeleteRequested += OnCardDeleteRequested;
                card.StatusToggleRequested += OnCardStatusToggleRequested;
                _cardsPanel.Controls.Add(card);
            }
        }

        _cardsPanel.ResumeLayout(true);
        AdjustCardWidths();
    }

    private void AdjustCardWidths()
    {
        var width = _cardsPanel.ClientSize.Width
                    - _cardsPanel.Padding.Horizontal
                    - SystemInformation.VerticalScrollBarWidth
                    - 8;
        width = Math.Max(width, 320);

        foreach (var card in _cardsPanel.Controls.OfType<PlantCard>())
        {
            card.Width = width;
        }
    }

    private void OnAddClick(object? sender, EventArgs e)
    {
        using var dialog = new PlantEditForm();
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.Result is null)
        {
            return;
        }

        using var db = new AppDbContext();
        db.Plants.Add(dialog.Result);
        db.SaveChanges();

        LoadPlants();
    }

    private void OnCardEditRequested(object? sender, PlantEventArgs e)
    {
        using var dialog = new PlantEditForm(e.Plant);
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.Result is null)
        {
            return;
        }

        using var db = new AppDbContext();
        var entity = db.Plants.Find(e.Plant.Id);
        if (entity is null)
        {
            LoadPlants();
            return;
        }

        entity.PlantName = dialog.Result.PlantName;
        entity.RoomLocation = dialog.Result.RoomLocation;
        entity.LastWatered = dialog.Result.LastWatered;
        entity.NeedsWater = dialog.Result.NeedsWater;
        db.SaveChanges();

        LoadPlants();
    }

    private void OnCardDeleteRequested(object? sender, PlantEventArgs e)
    {
        var answer = MessageBox.Show(
            this,
            $"Удалить растение «{e.Plant.PlantName}» из списка?",
            "Удаление растения",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        if (answer != DialogResult.Yes)
        {
            return;
        }

        using var db = new AppDbContext();
        var entity = db.Plants.Find(e.Plant.Id);
        if (entity is not null)
        {
            db.Plants.Remove(entity);
            db.SaveChanges();
        }

        LoadPlants();
    }

    private void OnCardStatusToggleRequested(object? sender, PlantEventArgs e)
    {
        using var db = new AppDbContext();
        var entity = db.Plants.Find(e.Plant.Id);
        if (entity is null)
        {
            LoadPlants();
            return;
        }

        entity.NeedsWater = !entity.NeedsWater;
        db.SaveChanges();

        LoadPlants();
    }
}
