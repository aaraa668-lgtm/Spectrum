namespace Spectrum;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    private Panel rootPanel = null!;
    private Panel menuPanel = null!;
    private PictureBox menuLogo = null!;
    private Button memoryButton = null!;
    private Button reflexButton = null!;
    private Button resultsButton = null!;
    private Button rulesButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) { components?.Dispose(); menuLogo.Image?.Dispose(); }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        rootPanel = new Panel();
        menuPanel = new Panel();
        menuLogo = new PictureBox();
        memoryButton = new Button();
        reflexButton = new Button();
        resultsButton = new Button();
        rulesButton = new Button();
        rootPanel.SuspendLayout();
        menuPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)menuLogo).BeginInit();
        SuspendLayout();
        // 
        // rootPanel
        // 
        rootPanel.BackColor = Color.FromArgb(17, 15, 35);
        rootPanel.Controls.Add(menuPanel);
        rootPanel.Dock = DockStyle.Fill;
        rootPanel.Location = new Point(0, 0);
        rootPanel.Margin = new Padding(3, 4, 3, 4);
        rootPanel.Name = "rootPanel";
        rootPanel.Size = new Size(1008, 844);
        rootPanel.TabIndex = 0;
        // 
        // menuPanel
        // 
        menuPanel.BackColor = Color.FromArgb(17, 15, 35);
        menuPanel.BackgroundImage = SPECTRUM.Properties.Resources.background;
        menuPanel.Controls.Add(menuLogo);
        menuPanel.Controls.Add(memoryButton);
        menuPanel.Controls.Add(reflexButton);
        menuPanel.Controls.Add(resultsButton);
        menuPanel.Controls.Add(rulesButton);
        menuPanel.Dock = DockStyle.Fill;
        menuPanel.Location = new Point(0, 0);
        menuPanel.Margin = new Padding(3, 4, 3, 4);
        menuPanel.Name = "menuPanel";
        menuPanel.Size = new Size(1008, 844);
        menuPanel.TabIndex = 0;
        menuPanel.Paint += menuPanel_Paint;
        // 
        // menuLogo
        // 
        menuLogo.Anchor = AnchorStyles.Top;
        menuLogo.BackColor = Color.Transparent;
        menuLogo.Location = new Point(106, 13);
        menuLogo.Margin = new Padding(3, 4, 3, 4);
        menuLogo.Name = "menuLogo";
        menuLogo.Size = new Size(571, 253);
        menuLogo.SizeMode = PictureBoxSizeMode.Zoom;
        menuLogo.TabIndex = 0;
        menuLogo.TabStop = false;
        // 
        // memoryButton
        // 
        memoryButton.Font = new Font("Showcard Gothic", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
        memoryButton.ForeColor = Color.FromArgb(192, 192, 255);
        memoryButton.Location = new Point(256, 327);
        memoryButton.Margin = new Padding(3, 4, 3, 4);
        memoryButton.Name = "memoryButton";
        memoryButton.Size = new Size(248, 42);
        memoryButton.TabIndex = 2;
        memoryButton.Text = "ИГРА НА ПАМЯТЬ";
        memoryButton.Click += memoryButton_Click;
        // 
        // reflexButton
        // 
        reflexButton.Font = new Font("Showcard Gothic", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
        reflexButton.ForeColor = Color.FromArgb(192, 192, 255);
        reflexButton.Location = new Point(256, 416);
        reflexButton.Margin = new Padding(3, 4, 3, 4);
        reflexButton.Name = "reflexButton";
        reflexButton.Size = new Size(248, 44);
        reflexButton.TabIndex = 3;
        reflexButton.Text = "ИГРА НА СКОРОСТЬ РЕАКЦИИ";
        reflexButton.Click += reflexButton_Click;
        // 
        // resultsButton
        // 
        resultsButton.Font = new Font("Showcard Gothic", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
        resultsButton.ForeColor = Color.FromArgb(192, 192, 255);
        resultsButton.Location = new Point(256, 603);
        resultsButton.Margin = new Padding(3, 4, 3, 4);
        resultsButton.Name = "resultsButton";
        resultsButton.Size = new Size(248, 42);
        resultsButton.TabIndex = 4;
        resultsButton.Text = "РЕКОРД";
        // 
        // rulesButton
        // 
        rulesButton.Font = new Font("Showcard Gothic", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
        rulesButton.ForeColor = Color.FromArgb(192, 192, 255);
        rulesButton.Location = new Point(256, 511);
        rulesButton.Margin = new Padding(3, 4, 3, 4);
        rulesButton.Name = "rulesButton";
        rulesButton.Size = new Size(248, 44);
        rulesButton.TabIndex = 5;
        rulesButton.Text = "ПРАВИЛА";
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(17, 15, 35);
        ClientSize = new Size(1008, 844);
        Controls.Add(rootPanel);
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(1026, 891);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "SPECTRUM — BETA 0.1";
        rootPanel.ResumeLayout(false);
        menuPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)menuLogo).EndInit();
        ResumeLayout(false);
    }

    private static void SetupButton(Button button, string text, Color color, int x, int y, int width, int height, int fontSize)
    {
        button.BackColor = color; button.FlatStyle = FlatStyle.Flat; button.FlatAppearance.BorderSize = 0;
        button.Font = new Font("Segoe UI", fontSize, FontStyle.Bold); button.ForeColor = Color.White;
        button.Location = new Point(x, y); button.Name = text.StartsWith("MEMORY") ? "memoryButton" : text.StartsWith("REFLEX") ? "reflexButton" : text == "МОИ РЕЗУЛЬТАТЫ" ? "resultsButton" : "rulesButton";
        button.Size = new Size(width, height); button.Text = text; button.UseVisualStyleBackColor = false;
        button.Anchor = AnchorStyles.Top;
    }
}
