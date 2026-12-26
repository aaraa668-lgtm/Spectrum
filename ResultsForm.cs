using Spectrum.Classes;

namespace Spectrum;

public sealed class ResultsForm : Form
{
    private readonly DataGridView table = new();

    public ResultsForm()
    {
        Text = "SPECTRUM — результаты"; StartPosition = FormStartPosition.CenterParent;
        Size = new Size(950, 570); MinimumSize = new Size(760, 450);
        BackColor = Color.FromArgb(13, 16, 32); ForeColor = Color.White;
        var title = new Label { Text = "ТАБЛИЦА РЕЗУЛЬТАТОВ", Dock = DockStyle.Top, Height = 68, TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 19, FontStyle.Bold), ForeColor = Color.White };
        table.Dock = DockStyle.Fill; table.ReadOnly = true; table.AllowUserToAddRows = false; table.AllowUserToDeleteRows = false;
        table.AllowUserToResizeRows = false; table.MultiSelect = false; table.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        table.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; table.RowHeadersVisible = false;
        table.BackgroundColor = Color.FromArgb(25, 31, 55); table.BorderStyle = BorderStyle.None;
        table.EnableHeadersVisualStyles = false; table.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(119, 96, 255);
        table.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; table.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        table.DefaultCellStyle.BackColor = Color.FromArgb(25, 31, 55); table.DefaultCellStyle.ForeColor = Color.White;
        table.DefaultCellStyle.SelectionBackColor = Color.FromArgb(65, 72, 112); table.DefaultCellStyle.SelectionForeColor = Color.White;
        table.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(31, 38, 65);
        table.Columns.Add("Player", "Игрок"); table.Columns.Add("Mode", "Режим"); table.Columns.Add("Level", "Уровень");
        table.Columns.Add("Score", "Очки"); table.Columns.Add("Round", "Раунд"); table.Columns.Add("Time", "Время, сек."); table.Columns.Add("Date", "Дата");
        foreach (var item in ScoreStore.Load().OrderByDescending(x => x.Score))
            table.Rows.Add(item.Player, item.Mode, item.Level, item.Score, item.Round, item.DurationSeconds, item.Date.ToString("dd.MM.yyyy HH:mm"));
        if (table.Rows.Count == 0) table.Rows.Add("—", "Пока нет игр", "—", "—", "—", "—", "—");
        var close = new Button { Text = "ЗАКРЫТЬ", Dock = DockStyle.Bottom, Height = 48, FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(119, 96, 255), ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
        close.FlatAppearance.BorderSize = 0; close.Click += (_, _) => Close();
        Controls.Add(table); Controls.Add(close); Controls.Add(title);
    }
}
