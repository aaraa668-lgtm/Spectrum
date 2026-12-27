using Spectrum.Classes;

namespace Spectrum;

public sealed class ResultsForm : Form
{
    private readonly DataGridView table = new();

    private void InitializeComponent()
    {
        dataGridView1 = new DataGridView();
        PlayerColumn = new DataGridViewTextBoxColumn();
        ModeColumn = new DataGridViewTextBoxColumn();
        LevelColumn = new DataGridViewTextBoxColumn();
        ScoreColumn = new DataGridViewTextBoxColumn();
        RoundColumn = new DataGridViewTextBoxColumn();
        DurationColumn = new DataGridViewTextBoxColumn();
        DateColumn = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
        SuspendLayout();
        // 
        // dataGridView1
        // 
        dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridView1.Columns.AddRange(new DataGridViewColumn[] { PlayerColumn, ModeColumn, LevelColumn, ScoreColumn, RoundColumn, DurationColumn, DateColumn });
        dataGridView1.Dock = DockStyle.Fill;
        dataGridView1.Location = new Point(0, 0);
        dataGridView1.Name = "dataGridView1";
        dataGridView1.RowHeadersWidth = 51;
        dataGridView1.Size = new Size(713, 475);
        dataGridView1.TabIndex = 0;
        // 
        // PlayerColumn
        // 
        PlayerColumn.HeaderText = "ишрок";
        PlayerColumn.MinimumWidth = 6;
        PlayerColumn.Name = "PlayerColumn";
        PlayerColumn.Width = 125;
        // 
        // ModeColumn
        // 
        ModeColumn.HeaderText = "режим";
        ModeColumn.MinimumWidth = 6;
        ModeColumn.Name = "ModeColumn";
        ModeColumn.Width = 125;
        // 
        // LevelColumn
        // 
        LevelColumn.HeaderText = "уровень";
        LevelColumn.MinimumWidth = 6;
        LevelColumn.Name = "LevelColumn";
        LevelColumn.Width = 125;
        // 
        // ScoreColumn
        // 
        ScoreColumn.HeaderText = "Очки";
        ScoreColumn.MinimumWidth = 6;
        ScoreColumn.Name = "ScoreColumn";
        ScoreColumn.Width = 125;
        // 
        // RoundColumn
        // 
        RoundColumn.HeaderText = "Раунд";
        RoundColumn.MinimumWidth = 6;
        RoundColumn.Name = "RoundColumn";
        RoundColumn.Width = 125;
        // 
        // DurationColumn
        // 
        DurationColumn.HeaderText = "время";
        DurationColumn.MinimumWidth = 6;
        DurationColumn.Name = "DurationColumn";
        DurationColumn.Width = 125;
        // 
        // DateColumn
        // 
        DateColumn.HeaderText = "Дата";
        DateColumn.MinimumWidth = 6;
        DateColumn.Name = "DateColumn";
        DateColumn.Width = 125;
        // 
        // ResultsForm
        // 
        ClientSize = new Size(713, 475);
        Controls.Add(dataGridView1);
        Name = "ResultsForm";
        ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
        ResumeLayout(false);

    }

    public ResultsForm()
    {
        Text = "SPECTRUM — результаты"; StartPosition = FormStartPosition.CenterParent;
        Size = new Size(950, 570); MinimumSize = new Size(760, 450);
        BackColor = Color.FromArgb(13, 16, 32); ForeColor = Color.White;
        var title = new Label
        {
            Text = "ТАБЛИЦА РЕЗУЛЬТАТОВ",
            Dock = DockStyle.Top,
            Height = 68,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 19, FontStyle.Bold),
            ForeColor = Color.White
        };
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
        var close = new Button
        {
            Text = "ЗАКРЫТЬ",
            Dock = DockStyle.Bottom,
            Height = 48,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(119, 96, 255),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };
        close.FlatAppearance.BorderSize = 0; close.Click += (_, _) => Close();
        Controls.Add(table); Controls.Add(close); Controls.Add(title);
    }
    private DataGridView dataGridView1;
    private DataGridViewTextBoxColumn PlayerColumn;
    private DataGridViewTextBoxColumn ModeColumn;
    private DataGridViewTextBoxColumn LevelColumn;
    private DataGridViewTextBoxColumn ScoreColumn;
    private DataGridViewTextBoxColumn RoundColumn;
    private DataGridViewTextBoxColumn DurationColumn;
    private DataGridViewTextBoxColumn DateColumn;
}
