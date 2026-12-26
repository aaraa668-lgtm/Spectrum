using Spectrum.Classes;

namespace Spectrum;

public sealed class GameForm : Form
{
    private static readonly Color[] Palette = { Color.FromArgb(255, 83, 105), Color.FromArgb(64, 174, 255), Color.FromArgb(76, 220, 157), Color.FromArgb(255, 199, 71) };
    private static readonly string[] ColorNames = { "КРАСНЫЙ", "СИНИЙ", "ЗЕЛЁНЫЙ", "ЖЁЛТЫЙ" };
    private readonly string mode;
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 1000 };
    private readonly Random random = new();
    private readonly Button[,] cells = new Button[4, 4]; // Игровое поле — двумерный массив.
    private readonly int[,] reflexColors = new int[4, 4];
    private readonly List<int> sequence = new();
    private readonly Label scoreLabel = new(), roundLabel = new(), timeLabel = new(), prompt = new();
    private int score, round = 1, seconds, elapsed, inputPosition, reflexTarget, generation;
    private bool acceptingInput;

    public GameForm(string selectedMode)
    {
        mode = selectedMode; seconds = GameSettings.Level == 1 ? 30 : GameSettings.Level == 2 ? 25 : 20;
        Text = "SPECTRUM — " + mode; StartPosition = FormStartPosition.CenterParent; Size = new Size(900, 780); MinimumSize = new Size(720, 650);
        BackColor = Color.FromArgb(13, 16, 32); ForeColor = Color.White; Font = new Font("Segoe UI", 10);
        BuildInterface(); timer.Tick += Timer_Tick; timer.Start();
        if (mode == "MEMORY") _ = StartMemoryRound(generation); else StartReflexRound();
        FormClosed += (_, _) => { timer.Stop(); generation++; };
    }

    private void BuildInterface()
    {
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24), ColumnCount = 1, RowCount = 4, BackColor = BackColor };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54)); Controls.Add(layout);
        var stats = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4 };
        for (int i = 0; i < 4; i++) stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        AddStat(stats, "SPECTRUM / " + mode, 0); AddStat(stats, "ОЧКИ: 0", 1, scoreLabel); AddStat(stats, "РАУНД: 1", 2, roundLabel); AddStat(stats, "ВРЕМЯ: " + seconds, 3, timeLabel);
        layout.Controls.Add(stats, 0, 0);
        prompt.Text = "ПРИГОТОВЬСЯ"; prompt.Dock = DockStyle.Fill; prompt.TextAlign = ContentAlignment.MiddleCenter;
        prompt.Font = new Font("Segoe UI", 15, FontStyle.Bold); prompt.ForeColor = Color.White; prompt.BackColor = Color.FromArgb(25, 31, 55); layout.Controls.Add(prompt, 0, 1);
        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 4, Padding = new Padding(8), BackColor = Color.FromArgb(25, 31, 55) };
        for (int i = 0; i < 4; i++) { grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25)); grid.RowStyles.Add(new RowStyle(SizeType.Percent, 25)); }
        for (int row = 0; row < 4; row++) for (int col = 0; col < 4; col++)
        {
            int r = row, c = col;
            var cell = new Button { Dock = DockStyle.Fill, Margin = new Padding(6), FlatStyle = FlatStyle.Flat, BackColor = Palette[(row * 4 + col) % 4], Cursor = Cursors.Hand };
            cell.FlatAppearance.BorderSize = 0; cell.Click += (_, _) => CellClicked(r, c); cells[row, col] = cell; grid.Controls.Add(cell, col, row);
        }
        layout.Controls.Add(grid, 0, 2);
        var bottom = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        var back = new Button { Text = "ЗАВЕРШИТЬ И ВЫЙТИ", Width = 220, Height = 42, BackColor = Color.FromArgb(48, 54, 82), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        back.Click += (_, _) => { timer.Stop(); Close(); }; bottom.Controls.Add(back); layout.Controls.Add(bottom, 0, 3);
    }

    private void AddStat(TableLayoutPanel panel, string text, int column, Label? target = null)
    {
        var label = target ?? new Label(); label.Text = text; label.Dock = DockStyle.Fill; label.TextAlign = ContentAlignment.MiddleCenter;
        label.ForeColor = Color.White; label.Font = new Font("Segoe UI", 10, FontStyle.Bold); panel.Controls.Add(label, column, 0);
    }

    private async Task StartMemoryRound(int token)
    {
        acceptingInput = false; inputPosition = 0; roundLabel.Text = "РАУНД: " + round; prompt.Text = "ЗАПОМНИ ПОСЛЕДОВАТЕЛЬНОСТЬ";
        sequence.Add(random.Next(16)); await Task.Delay(500); if (!await PlaySequence(token)) return;
        acceptingInput = true; prompt.Text = "ТВОЯ ОЧЕРЕДЬ — ПОВТОРИ!";
    }

    private async Task<bool> PlaySequence(int token)
    {
        foreach (int index in sequence)
        {
            if (token != generation || IsDisposed) return false;
            int r = index / 4, c = index % 4; cells[r, c].BackColor = Color.White;
            await Task.Delay(420); if (token != generation || IsDisposed) return false;
            cells[r, c].BackColor = Palette[index % 4]; await Task.Delay(170);
        }
        return token == generation && !IsDisposed;
    }

    private void StartReflexRound()
    {
        acceptingInput = true; reflexTarget = random.Next(4); prompt.Text = "НАЖМИ НА ЦВЕТ: " + ColorNames[reflexTarget];
        for (int r = 0; r < 4; r++) for (int c = 0; c < 4; c++) { reflexColors[r, c] = random.Next(4); cells[r, c].BackColor = Palette[reflexColors[r, c]]; }
    }

    private void CellClicked(int row, int col)
    {
        if (!acceptingInput) return;
        if (mode == "MEMORY")
        {
            if (row * 4 + col != sequence[inputPosition]) { EndGame("Последовательность нарушена!"); return; }
            score += 10; inputPosition++; scoreLabel.Text = "ОЧКИ: " + score; acceptingInput = false;
            int token = generation;
            if (inputPosition == sequence.Count) { round++; _ = NextRound(token); } else _ = Replay(token);
        }
        else if (reflexColors[row, col] == reflexTarget)
        { score += 10; round++; scoreLabel.Text = "ОЧКИ: " + score; roundLabel.Text = "РАУНД: " + round; StartReflexRound(); }
        else { score = Math.Max(0, score - 5); scoreLabel.Text = "ОЧКИ: " + score; }
    }

    private async Task Replay(int token)
    {
        prompt.Text = "ВЕРНО! ПОВТОРИМ…"; await Task.Delay(300); if (!await PlaySequence(token)) return;
        acceptingInput = true; prompt.Text = "ПРОДОЛЖАЙ ПОСЛЕДОВАТЕЛЬНОСТЬ";
    }

    private async Task NextRound(int token)
    { prompt.Text = "ОТЛИЧНО! СЛЕДУЮЩИЙ РАУНД"; await Task.Delay(450); if (token == generation && !IsDisposed) await StartMemoryRound(token); }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        elapsed++; seconds--; timeLabel.Text = "ВРЕМЯ: " + seconds;
        if (seconds <= 0) EndGame("Время вышло!");
    }

    private void EndGame(string reason)
    {
        if (IsDisposed) return; timer.Stop(); acceptingInput = false; generation++;
        string player = AskPlayerName();
        ScoreStore.Save(new ScoreEntry { Player = player, Mode = mode, Level = GameSettings.Level, Score = score, Round = round, DurationSeconds = elapsed, Date = DateTime.Now });
        MessageBox.Show($"{reason}\nИгрок: {player}\nРежим: {mode}\nОчки: {score}\nРаунд: {round}\nВремя: {elapsed} сек.", "Игра окончена", MessageBoxButtons.OK, MessageBoxIcon.Information);
        Close();
    }

    private string AskPlayerName()
    {
        using var dialog = new Form { Text = "Результат", Size = new Size(360, 165), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };
        var input = new TextBox { Left = 18, Top = 18, Width = 305, Text = "Игрок" };
        var ok = new Button { Text = "Сохранить", Left = 218, Top = 60, Width = 105, DialogResult = DialogResult.OK };
        dialog.Controls.Add(input); dialog.Controls.Add(ok); dialog.AcceptButton = ok;
        return dialog.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(input.Text) ? input.Text.Trim() : "Игрок";
    }
}
