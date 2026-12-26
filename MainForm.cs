using Spectrum.Classes;

namespace Spectrum;

public sealed partial class MainForm : Form
{
    private static readonly Color Bg = Color.FromArgb(13, 16, 32);
    private static readonly Color Surface = Color.FromArgb(25, 31, 55);
    private static readonly Color Accent = Color.FromArgb(119, 96, 255);
    private readonly Panel content = new() { Dock = DockStyle.Fill, BackColor = Bg, Padding = new Padding(34) };
    private readonly MenuStrip menu = new() { BackColor = Color.FromArgb(19, 23, 43), ForeColor = Color.White, Font = new Font("Segoe UI", 10) };

    public MainForm()
    {
        Text = "SPECTRUM — игра на память и реакцию";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(900, 650);
        Size = new Size(1120, 780);
        BackColor = Bg;
        Font = new Font("Segoe UI", 10);
        BuildMenuStrip();
        Controls.Add(content);
        Controls.Add(menu);
        MainMenuStrip = menu;
        ShowHome();
    }

    private void BuildMenuStrip()
    {
        var game = new ToolStripMenuItem("Игра");
        game.DropDownItems.Add("Главное меню", null, (_, _) => ShowHome());
        game.DropDownItems.Add("MEMORY", null, (_, _) => StartGame("MEMORY"));
        game.DropDownItems.Add("REFLEX", null, (_, _) => StartGame("REFLEX"));
        game.DropDownItems.Add("Выход", null, (_, _) => Close());
        var levels = new ToolStripMenuItem("Уровни");
        levels.DropDownItems.Add("Обычный", null, (_, _) => GameSettings.Level = 1);
        levels.DropDownItems.Add("Сложный", null, (_, _) => GameSettings.Level = 2);
        levels.DropDownItems.Add("Эксперт", null, (_, _) => GameSettings.Level = 3);
        var files = new ToolStripMenuItem("Файлы");
        files.DropDownItems.Add("Загрузить результаты…", null, (_, _) => ImportResults());
        files.DropDownItems.Add("Сохранить результаты как…", null, (_, _) => ExportResults());
        var help = new ToolStripMenuItem("Справка");
        help.DropDownItems.Add("О программе", null, (_, _) => MessageBox.Show("SPECTRUM — игра на память и скорость реакции.\nРазработано на C# и Windows Forms.", "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information));
        help.DropDownItems.Add("Правила", null, (_, _) => MessageBox.Show("MEMORY: запоминай последовательность подсвеченных клеток и повторяй её.\nREFLEX: выбирай на поле клетки указанного цвета.\nЗа правильные ответы начисляются очки.", "Правила игры", MessageBoxButtons.OK, MessageBoxIcon.Information));
        menu.Items.AddRange(new ToolStripItem[] { game, levels, files, help });
    }

    private Label MakeLabel(string text, int size, Color color, bool bold = true) => new()
    {
        Text = text, AutoSize = true, ForeColor = color,
        Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
        BackColor = Color.Transparent
    };

    private Button MakeButton(string text, Color color, int height = 58)
    {
        var button = new Button { Text = text, Height = height, Width = 310, BackColor = color, ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11, FontStyle.Bold), Cursor = Cursors.Hand,
            Margin = new Padding(8), UseVisualStyleBackColor = false };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(color, .14f);
        return button;
    }

    private void ShowHome()
    {
        content.Controls.Clear();
        var center = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, BackColor = Bg };
        center.RowStyles.Add(new RowStyle(SizeType.Percent, 24));
        center.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
        center.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        center.RowStyles.Add(new RowStyle(SizeType.Absolute, 210));
        center.RowStyles.Add(new RowStyle(SizeType.Percent, 24));
        var title = MakeLabel("S P E C T R U M", 34, Color.White);
        title.Anchor = AnchorStyles.Bottom; title.Margin = new Padding(0, 0, 0, 12);
        center.Controls.Add(title, 0, 1);
        var subtitle = MakeLabel("ИГРА НА ПАМЯТЬ  •  ВНИМАНИЕ  •  РЕАКЦИЮ", 10, Color.FromArgb(169, 178, 210), false);
        subtitle.Anchor = AnchorStyles.Top; center.Controls.Add(subtitle, 0, 2);
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Anchor = AnchorStyles.None, AutoSize = true, BackColor = Bg };
        var memory = MakeButton("ИГРАТЬ — MEMORY", Accent); memory.Click += (_, _) => StartGame("MEMORY");
        var reflex = MakeButton("ИГРАТЬ — REFLEX", Color.FromArgb(31, 156, 177)); reflex.Click += (_, _) => StartGame("REFLEX");
        var results = MakeButton("ТАБЛИЦА РЕЗУЛЬТАТОВ", Surface); results.Click += (_, _) => new ResultsForm().ShowDialog(this);
        buttons.Controls.AddRange(new Control[] { memory, reflex, results });
        center.Controls.Add(buttons, 0, 3);
        content.Controls.Add(center);
    }

    private void StartGame(string mode)
    {
        using var game = new GameForm(mode);
        game.ShowDialog(this);
    }

    private void ExportResults()
    {
        using var dialog = new SaveFileDialog { Filter = "JSON-файл (*.json)|*.json", FileName = "spectrum-results.json", Title = "Сохранить результаты" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try { ScoreStore.Export(dialog.FileName); MessageBox.Show("Результаты сохранены.", "SPECTRUM", MessageBoxButtons.OK, MessageBoxIcon.Information); }
        catch (Exception ex) { MessageBox.Show("Не удалось сохранить файл: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void ImportResults()
    {
        using var dialog = new OpenFileDialog { Filter = "JSON-файл (*.json)|*.json", Title = "Загрузить результаты" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try { ScoreStore.Import(dialog.FileName); MessageBox.Show("Результаты загружены.", "SPECTRUM", MessageBoxButtons.OK, MessageBoxIcon.Information); }
        catch (Exception ex) { MessageBox.Show("Не удалось загрузить файл: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
