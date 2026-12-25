#nullable enable

namespace Feedback.WinForms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = new System.ComponentModel.Container();
    private TableLayoutPanel layout = null!;
    private Label lblInput = null!;
    private TextBox txtInput = null!;
    private FlowLayoutPanel commands = null!;
    private ComboBox cmbEngine = null!;
    private Button btnAnalyze = null!;
    private Button btnBatch = null!;
    private Button btnCancel = null!;
    private CheckBox chkObserve = null!;
    private ProgressBar bar = null!;
    private Label lblResult = null!;
    private TextBox txtDebug = null!;
    private DataGridView grid = null!;
    private FlowLayoutPanel history = null!;
    private Button btnSave = null!;
    private Button btnLoad = null!;
    private Button btnPing = null!;
    private Label lblPing = null!;
    private Label lblState = null!;
    private Label lblStatus = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        layout = new TableLayoutPanel();
        lblInput = new Label();
        txtInput = new TextBox();
        commands = new FlowLayoutPanel();
        cmbEngine = new ComboBox();
        btnAnalyze = new Button();
        btnBatch = new Button();
        btnCancel = new Button();
        chkObserve = new CheckBox();
        bar = new ProgressBar();
        lblResult = new Label();
        txtDebug = new TextBox();
        grid = new DataGridView();
        history = new FlowLayoutPanel();
        btnSave = new Button();
        btnLoad = new Button();
        btnPing = new Button();
        lblPing = new Label();
        lblState = new Label();
        lblStatus = new Label();
        layout.SuspendLayout();
        commands.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        history.SuspendLayout();
        SuspendLayout();
        //
        // layout
        //
        layout.ColumnCount = 1;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.Controls.Add(txtInput, 0, 1);
        layout.Controls.Add(commands, 0, 2);
        layout.Controls.Add(bar, 0, 3);
        layout.Controls.Add(lblResult, 0, 4);
        layout.Controls.Add(txtDebug, 0, 5);
        layout.Controls.Add(grid, 0, 6);
        layout.Controls.Add(history, 0, 7);
        layout.Controls.Add(lblState, 0, 8);
        layout.Controls.Add(lblStatus, 0, 9);
        layout.Controls.Add(lblInput, 0, 0);
        layout.Dock = DockStyle.Fill;
        layout.Location = new Point(0, 0);
        layout.Name = "layout";
        layout.Padding = new Padding(16);
        layout.RowCount = 10;
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        layout.Size = new Size(2774, 1479);
        layout.TabIndex = 0;
        //
        // lblInput
        //
        lblInput.AutoSize = true;
        lblInput.Location = new Point(19, 16);
        lblInput.Name = "lblInput";
        lblInput.Size = new Size(412, 26);
        lblInput.TabIndex = 0;
        lblInput.Text = "Отзыв о тренировочном заезде";
        //
        // txtInput
        //
        txtInput.Dock = DockStyle.Fill;
        txtInput.Location = new Point(19, 45);
        txtInput.Multiline = true;
        txtInput.Name = "txtInput";
        txtInput.ScrollBars = ScrollBars.Vertical;
        txtInput.Size = new Size(2736, 72);
        txtInput.TabIndex = 1;
        //
        // commands
        //
        commands.Controls.Add(cmbEngine);
        commands.Controls.Add(btnAnalyze);
        commands.Controls.Add(btnBatch);
        commands.Controls.Add(btnCancel);
        commands.Controls.Add(chkObserve);
        commands.Dock = DockStyle.Fill;
        commands.Location = new Point(19, 123);
        commands.Name = "commands";
        commands.Size = new Size(2736, 38);
        commands.TabIndex = 2;
        commands.WrapContents = false;
        //
        // cmbEngine
        //
        cmbEngine.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbEngine.Location = new Point(3, 3);
        cmbEngine.Name = "cmbEngine";
        cmbEngine.Size = new Size(155, 45);
        cmbEngine.TabIndex = 0;
        //
        // btnAnalyze
        //
        btnAnalyze.AutoSize = true;
        btnAnalyze.Location = new Point(164, 3);
        btnAnalyze.Name = "btnAnalyze";
        btnAnalyze.Size = new Size(217, 47);
        btnAnalyze.TabIndex = 1;
        btnAnalyze.Text = "Анализировать";
        //
        // btnBatch
        //
        btnBatch.AutoSize = true;
        btnBatch.Location = new Point(387, 3);
        btnBatch.Name = "btnBatch";
        btnBatch.Size = new Size(175, 47);
        btnBatch.TabIndex = 2;
        btnBatch.Text = "24 примера";
        //
        // btnCancel
        //
        btnCancel.AutoSize = true;
        btnCancel.Location = new Point(568, 3);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(121, 47);
        btnCancel.TabIndex = 3;
        btnCancel.Text = "Отмена";
        //
        // chkObserve
        //
        chkObserve.AutoSize = true;
        chkObserve.Location = new Point(695, 3);
        chkObserve.Name = "chkObserve";
        chkObserve.Size = new Size(421, 41);
        chkObserve.TabIndex = 4;
        chkObserve.Text = "Наблюдение: 100 мс на отзыв";
        //
        // bar
        //
        bar.Dock = DockStyle.Fill;
        bar.Location = new Point(19, 167);
        bar.Name = "bar";
        bar.Size = new Size(2736, 18);
        bar.TabIndex = 3;
        //
        // lblResult
        //
        lblResult.AutoEllipsis = true;
        lblResult.Dock = DockStyle.Fill;
        lblResult.Location = new Point(19, 188);
        lblResult.Name = "lblResult";
        lblResult.Size = new Size(2736, 44);
        lblResult.TabIndex = 4;
        //
        // txtDebug
        //
        txtDebug.Dock = DockStyle.Fill;
        txtDebug.Location = new Point(19, 235);
        txtDebug.Multiline = true;
        txtDebug.Name = "txtDebug";
        txtDebug.ReadOnly = true;
        txtDebug.ScrollBars = ScrollBars.Vertical;
        txtDebug.Size = new Size(2736, 66);
        txtDebug.TabIndex = 5;
        //
        // grid
        //
        grid.AutoGenerateColumns = false;
        grid.Columns.AddRange(
            new DataGridViewTextBoxColumn { HeaderText = "Отзыв", DataPropertyName = "Text", FillWeight = 220 },
            new DataGridViewTextBoxColumn { HeaderText = "Класс", DataPropertyName = "Label" },
            new DataGridViewTextBoxColumn { HeaderText = "Вероятность", DataPropertyName = "PositiveProbability", DefaultCellStyle = new DataGridViewCellStyle { Format = "F6" } },
            new DataGridViewTextBoxColumn { HeaderText = "Уверенность", DataPropertyName = "Confidence", DefaultCellStyle = new DataGridViewCellStyle { Format = "P1" } },
            new DataGridViewTextBoxColumn { HeaderText = "Время, мс", DataPropertyName = "InferenceMilliseconds", DefaultCellStyle = new DataGridViewCellStyle { Format = "F4" } },
            new DataGridViewTextBoxColumn { HeaderText = "Средство", DataPropertyName = "Engine" });
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.ColumnHeadersHeight = 46;
        grid.Dock = DockStyle.Fill;
        grid.Location = new Point(19, 307);
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.RowHeadersWidth = 82;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(2736, 1031);
        grid.TabIndex = 6;
        //
        // history
        //
        history.Controls.Add(btnSave);
        history.Controls.Add(btnLoad);
        history.Controls.Add(btnPing);
        history.Controls.Add(lblPing);
        history.Dock = DockStyle.Fill;
        history.Location = new Point(19, 1344);
        history.Name = "history";
        history.Size = new Size(2736, 32);
        history.TabIndex = 7;
        history.WrapContents = false;
        //
        // btnSave
        //
        btnSave.AutoSize = true;
        btnSave.Location = new Point(3, 3);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(275, 47);
        btnSave.TabIndex = 0;
        btnSave.Text = "Сохранить историю";
        //
        // btnLoad
        //
        btnLoad.AutoSize = true;
        btnLoad.Location = new Point(284, 3);
        btnLoad.Name = "btnLoad";
        btnLoad.Size = new Size(264, 47);
        btnLoad.TabIndex = 1;
        btnLoad.Text = "Загрузить историю";
        //
        // btnPing
        //
        btnPing.AutoSize = true;
        btnPing.Location = new Point(554, 3);
        btnPing.Name = "btnPing";
        btnPing.Size = new Size(253, 47);
        btnPing.TabIndex = 2;
        btnPing.Text = "Проверить отклик";
        //
        // lblPing
        //
        lblPing.AutoSize = true;
        lblPing.Location = new Point(813, 0);
        lblPing.Name = "lblPing";
        lblPing.Padding = new Padding(8);
        lblPing.Size = new Size(16, 53);
        lblPing.TabIndex = 3;
        //
        // lblState
        //
        lblState.Dock = DockStyle.Fill;
        lblState.Location = new Point(19, 1379);
        lblState.Name = "lblState";
        lblState.Size = new Size(2736, 42);
        lblState.TabIndex = 8;
        //
        // lblStatus
        //
        lblStatus.Dock = DockStyle.Fill;
        lblStatus.Location = new Point(19, 1421);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(2736, 42);
        lblStatus.TabIndex = 9;
        //
        // MainForm
        //
        ClientSize = new Size(2774, 1479);
        Controls.Add(layout);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(2800, 1550);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Отзывы о заездах";
        layout.ResumeLayout(false);
        layout.PerformLayout();
        commands.ResumeLayout(false);
        commands.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        history.ResumeLayout(false);
        history.PerformLayout();
        ResumeLayout(false);
    }
}
