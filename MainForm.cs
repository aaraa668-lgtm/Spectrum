using Spectrum.Classes;

namespace Spectrum;
// ВСЯ ИГРА ЭТО ОРГОМНЫЙ КОСТЫЛЬ ПОКА ЧТО)
public sealed partial class MainForm : Form
{
    private static readonly Color Bg = Color.FromArgb(17, 15, 35);
    private static readonly Color Surface = Color.FromArgb(32, 27, 57);
    private static readonly Color Muted = Color.FromArgb(174, 166, 202);
    private static readonly Color Pink = Color.FromArgb(255, 75, 171);
    private static readonly Color Cyan = Color.FromArgb(55, 207, 230);
    private static readonly Color[] Palette = {
        Color.FromArgb(255, 83, 105), Color.FromArgb(64, 174, 255),
        Color.FromArgb(76, 220, 157), Color.FromArgb(255, 199, 71)
    };
    private static readonly string[] ColorNames = { "КРАСНЫЙ", "СИНИЙ", "ЗЕЛЁНЫЙ", "ЖЁЛТЫЙ" };

    private readonly System.Windows.Forms.Timer gameTimer = new() { Interval = 1000 };
    private readonly Random random = new();
    private readonly Button[] cells = new Button[16];
    private readonly List<int> sequence = new();
    private Panel root = null!;
    private Label scoreLabel = null!, roundLabel = null!, timeLabel = null!, promptLabel = null!;
    private string mode = "";
    private int score, round, seconds, inputPosition, reflexTarget, generation;
    private bool acceptingInput;
    private readonly int[] reflexColors = new int[16];

    public MainForm()
    {
        InitializeComponent();
        BackColor = Bg;
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10);
        DoubleBuffered = true;
        gameTimer.Tick += GameTimer_Tick;
        memoryButton.Click += (_, _) => StartGame("MEMORY");
        reflexButton.Click += (_, _) => StartGame("REFLEX");
        resultsButton.Click += (_, _) => ShowResults();
        rulesButton.Click += (_, _) => ShowRules();
        ShowMenu();
    }

    private Label Label(string text, int size, Color color, bool bold = true) => new()
    {
        Text = text,
        AutoSize = true,
        ForeColor = color,
        Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
        BackColor = Color.Transparent
    };

    private Button Button(string text, Color color, int height = 58)
    {
        var b = new Button
        {
            Text = text,
            Height = height,
            Dock = DockStyle.Fill,
            BackColor = color,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(7),
            UseVisualStyleBackColor = false
        };
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = ControlPaint.Light(color, .16f);
        return b;
    }

    private void ResetScreen()
    {
        generation++;
        gameTimer.Stop(); acceptingInput = false;
        rootPanel.Controls.Clear();
        root = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Bg,
            Padding = new Padding(24),
            BackgroundImageLayout = ImageLayout.Stretch
        };
        var backgroundPath = Path.Combine(AppContext.BaseDirectory, "Resources", "background.png");
        if (File.Exists(backgroundPath)) 
            root.BackgroundImage = Image.FromFile(backgroundPath);
        rootPanel.Controls.Add(root);
    }

    private void ShowMenu()
    {
        generation++;
        gameTimer.Stop();
        acceptingInput = false;
        rootPanel.Controls.Clear();
        rootPanel.Controls.Add(menuPanel);
        menuPanel.Dock = DockStyle.Fill;
        menuPanel.Visible = true;
        var logoPath = Path.Combine(AppContext.BaseDirectory, "Resources", "spectrum-logo.png");
        if (File.Exists(logoPath))
        {
            menuLogo.Image?.Dispose();
            menuLogo.Image = Image.FromFile(logoPath);
        }
    }

    private void ShowRules()
    {
        MessageBox.Show("MEMORY\nСмотри на подсвеченные клетки и повторяй их в том же порядке. После каждого правильного нажатия последовательность показывается снова. Каждый раунд добавляется новая клетка. Ошибка завершает игру.\n\nREFLEX\nНайди на поле клетку указанного цвета. За правильный ответ получаешь очки и новое задание. На всё испытание даётся 30 секунд.",
            "ПРАВИЛА SPECTRUM", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void StartGame(string selectedMode)
    {
        mode = selectedMode; score = 0; round = 1; seconds = 30; sequence.Clear();
        ResetScreen();
        var outer = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, BackColor = Bg };
        outer.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        outer.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
        outer.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        outer.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        root.Controls.Add(outer);

        var top = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, BackColor = Bg };
        top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));

        for (int i = 1; i < 4; i++)
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));

        var heading = Label("SPECTRUM  /  " + mode, 19, Pink); heading.Anchor = AnchorStyles.Left; top.Controls.Add(heading, 0, 0);
        scoreLabel = Label("ОЧКИ  0", 12, Color.White); scoreLabel.Anchor = AnchorStyles.None; top.Controls.Add(scoreLabel, 1, 0);
        roundLabel = Label("РАУНД  1", 12, Color.White); roundLabel.Anchor = AnchorStyles.None; top.Controls.Add(roundLabel, 2, 0);
        timeLabel = Label("ВРЕМЯ  30", 12, Color.FromArgb(255, 204, 91)); timeLabel.Anchor = AnchorStyles.None; top.Controls.Add(timeLabel, 3, 0);
        outer.Controls.Add(top, 0, 0);

        var promptCard = new Panel { Dock = DockStyle.Fill, BackColor = Surface, Margin = new Padding(8, 5, 8, 8), Padding = new Padding(12) };
        promptLabel = Label("ПРИГОТОВЬСЯ", 17, Color.White); promptLabel.Dock = DockStyle.Fill; promptLabel.TextAlign = ContentAlignment.MiddleCenter;
        promptCard.Controls.Add(promptLabel); outer.Controls.Add(promptCard, 0, 1);

        // Поле MEMORY компактнее, чтобы последовательность было удобнее отслеживать.
        var fieldSize = mode == "MEMORY" ? 390 : 500;
        var gridHost = new Panel { Dock = DockStyle.Fill, BackColor = Bg };
        var grid = new TableLayoutPanel
        {
            Size = new Size(fieldSize, fieldSize),
            Anchor = AnchorStyles.None,
            ColumnCount = 4,
            RowCount = 4,
            BackColor = Surface,
            Padding = new Padding(7),
            Location = new Point(Math.Max(0, (gridHost.ClientSize.Width - fieldSize) / 2),
                                 Math.Max(0, (gridHost.ClientSize.Height - fieldSize) / 2))
        };
        gridHost.Resize += (_, _) =>
        {
            grid.Left = Math.Max(0, (gridHost.ClientSize.Width - grid.Width) / 2);
            grid.Top = Math.Max(0, (gridHost.ClientSize.Height - grid.Height) / 2);
        };
        for (int i = 0; i < 4; i++) 
        {   grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25)); 
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 25)); }
        for (int i = 0; i < 16; i++)
        {
            int index = i;
            var cell = Button("", Palette[i % 4], 50);
            cell.Margin = new Padding(mode == "MEMORY" ? 5 : 7);
            cell.FlatAppearance.BorderSize = 0;
            cell.Click += (_, _) => CellClicked(index); cells[i] = cell; grid.Controls.Add(cell, i % 4, i / 4);
        }
        gridHost.Controls.Add(grid); outer.Controls.Add(gridHost, 0, 2);

        var bottom = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, BackColor = Bg };
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        var hint = Label(mode == "MEMORY" ? "ЗАПОМИНАЙ ПО ПОРЯДКУ" : "ВЫБИРАЙ НУЖНЫЙ ЦВЕТ", 10, Muted, false); hint.Anchor = AnchorStyles.Left; bottom.Controls.Add(hint, 0, 0);
        var back = Button("В МЕНЮ", Surface, 42); back.Click += (_, _) => ShowMenu(); bottom.Controls.Add(back, 1, 0);
        outer.Controls.Add(bottom, 0, 3);

        gameTimer.Start();
        if (mode == "MEMORY") _ = StartMemoryRound(generation);
        else StartReflexRound();
    }

    private async Task StartMemoryRound(int roundGeneration)
    {
        acceptingInput = false; inputPosition = 0;
        roundLabel.Text = "РАУНД  " + round;
        promptLabel.Text = "ЗАПОМНИ ПОСЛЕДОВАТЕЛЬНОСТЬ";
        sequence.Add(random.Next(16));
        await Task.Delay(650);
        if (!await PlayMemorySequence(roundGeneration)) return;
        acceptingInput = true;
        promptLabel.Text = "ТВОЯ ОЧЕРЕДЬ — ПОВТОРИ!";
    }

    // Показывает игроку всю накопленную последовательность.
    private async Task<bool> PlayMemorySequence(int roundGeneration)
    {
        for (int i = 0; i < sequence.Count; i++)
        {
            if (roundGeneration != generation || IsDisposed) return false;
            int cellIndex = sequence[i];
            cells[cellIndex].BackColor = Color.White;
            await Task.Delay(420);
            if (roundGeneration != generation || IsDisposed) return false;
            cells[cellIndex].BackColor = Palette[cellIndex % 4];
            await Task.Delay(180);
        }
        return roundGeneration == generation && !IsDisposed;
    }

    private void StartReflexRound()
    {
        acceptingInput = true; reflexTarget = random.Next(4);
        promptLabel.Text = "НАЖМИ НА ЦВЕТ:   " + ColorNames[reflexTarget];
        for (int i = 0; i < cells.Length; i++)
        {
            reflexColors[i] = random.Next(4); cells[i].BackColor = Palette[reflexColors[i]];
        }
    }

    private void CellClicked(int index)
    {
        if (!acceptingInput) return;
        if (mode == "MEMORY")
        {
            if (index == sequence[inputPosition])
            {
                inputPosition++; score += 10; scoreLabel.Text = "ОЧКИ  " + score;
                acceptingInput = false;
                if (inputPosition == sequence.Count)
                {
                    round++;
                    int current = generation;
                    _ = NextMemoryRound(current);
                }
                else
                {
                    // После каждого правильного нажатия снова показываем всю последовательность.
                    int current = generation;
                    _ = ReplayAfterCorrectAnswer(current);
                }
            }
            else EndGame("Последовательность нарушена!");
        }
        else if (mode == "REFLEX")
        {
            if (reflexColors[index] == reflexTarget)
            {
                score += 10; round++; scoreLabel.Text = "ОЧКИ  " + score; roundLabel.Text = "РАУНД  " + round;
                StartReflexRound();
            }
            else
            {
                score = Math.Max(0, score - 5); scoreLabel.Text = "ОЧКИ  " + score;
                promptLabel.Text = "НЕВЕРНО! ИЩИ:   " + ColorNames[reflexTarget];
            }
        }
    }

    private async Task ReplayAfterCorrectAnswer(int currentGeneration)
    {
        promptLabel.Text = "ВЕРНО! ПОВТОРИМ ПОСЛЕДОВАТЕЛЬНОСТЬ…";
        await Task.Delay(350);
        if (currentGeneration != generation || IsDisposed) 
            return;
        if (!await PlayMemorySequence(currentGeneration)) 
            return;
        acceptingInput = true;
        promptLabel.Text = "ПРОДОЛЖАЙ — СЛЕДУЮЩАЯ КЛЕТКА!";
    }

    private async Task NextMemoryRound(int currentGeneration)
    {
        promptLabel.Text = "ОТЛИЧНО! СЛЕДУЮЩИЙ РАУНД…";
        await Task.Delay(550);
        if (currentGeneration == generation && !IsDisposed)
            await StartMemoryRound(currentGeneration);
    }

    private void GameTimer_Tick(object? sender, EventArgs e)
    {
        seconds--; timeLabel.Text = "ВРЕМЯ  " + seconds;
        if (seconds <= 0) 
            EndGame("Время вышло!");
    }

    private void EndGame(string message)
    {
        gameTimer.Stop(); acceptingInput = false; generation++;
        ScoreStore.Save(mode, score);
        var answer = MessageBox.Show($"{message}\n\nРежим: {mode}\nОчки: {score}\nРаунд: {round}\n\nВернуться в меню?", "ИГРА ОКОНЧЕНА", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
        if (answer == DialogResult.Yes) 
            ShowMenu();
        else Close();
    }

    private void ShowResults()
    {
        ResetScreen();
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(55), BackColor = Bg, ColumnCount = 1, RowCount = 3 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
        root.Controls.Add(layout);

        var title = Label("ТВОИ РЕЗУЛЬТАТЫ", 25, Pink);
        title.Anchor = AnchorStyles.None; 
        layout.Controls.Add(title, 0, 0);
        var list = new ListBox { Dock = DockStyle.Fill, BackColor = Surface, ForeColor = Color.White, Font = new Font("Segoe UI", 12), BorderStyle = BorderStyle.None, IntegralHeight = false };
        var entries = ScoreStore.Load().OrderByDescending(x => x.Score).Take(30).ToList();


        if (entries.Count == 0)
            list.Items.Add("Пока нет результатов. Сыграй первую партию!");

        else foreach (var entry in entries)
                list.Items.Add($"{entry.Mode,-8}   {entry.Score,5} очков     {entry.Date:g}");
        layout.Controls.Add(list, 0, 1);
        var back = Button("НАЗАД", Surface, 48); 
        back.Click += (_, _) => ShowMenu(); 
        layout.Controls.Add(back, 0, 2);
    }

    private void reflexButton_Click(object sender, EventArgs e)
    {

    }

    private void label2_Click(object sender, EventArgs e)
    {

    }

    private void memoryButton_Click(object sender, EventArgs e)
    {

    }

    private void menuPanel_Paint(object sender, PaintEventArgs e)
    {

    }
}
