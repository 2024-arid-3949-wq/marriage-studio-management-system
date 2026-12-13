namespace MarriageEvent_ADBMS_Project;

partial class AddEvent
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        txtEventIdLabel = new Label { AutoSize = true, Location = new Point(24, 24), Name = "txtEventIdLabel", Size = new Size(130, 20), Text = "Event ID *" };
        txtTypeLabel = new Label { AutoSize = true, Location = new Point(24, 82), Name = "txtTypeLabel", Size = new Size(130, 20), Text = "Event Type *" };
        txtDateLabel = new Label { AutoSize = true, Location = new Point(24, 140), Name = "txtDateLabel", Size = new Size(130, 20), Text = "Date (yyyy-MM-dd) *" };
        txtTimeLabel = new Label { AutoSize = true, Location = new Point(24, 198), Name = "txtTimeLabel", Size = new Size(130, 20), Text = "Time (HH:mm) *" };
        txtStatusLabel = new Label { AutoSize = true, Location = new Point(24, 256), Name = "txtStatusLabel", Size = new Size(130, 20), Text = "Status *" };
        txtEventId = new TextBox { Location = new Point(160, 20), Name = "txtEventId", Size = new Size(220, 27), TabIndex = 0 };
        txtType = new TextBox { Location = new Point(160, 78), Name = "txtType", Size = new Size(220, 27), TabIndex = 1 };
        txtDate = new TextBox { Location = new Point(160, 136), Name = "txtDate", Size = new Size(220, 27), TabIndex = 2 };
        txtTime = new TextBox { Location = new Point(160, 194), Name = "txtTime", Size = new Size(220, 27), TabIndex = 3 };
        txtStatus = new TextBox { Location = new Point(160, 252), Name = "txtStatus", Size = new Size(220, 27), TabIndex = 4 };
        btnAdd = new Button { Location = new Point(25, 560), Name = "btnAdd", Size = new Size(90, 34), Text = "Add", UseVisualStyleBackColor = true };
        btnUpdate = new Button { Location = new Point(140, 560), Name = "btnUpdate", Size = new Size(90, 34), Text = "Update", UseVisualStyleBackColor = true };
        btnDelete = new Button { Location = new Point(255, 560), Name = "btnDelete", Size = new Size(90, 34), Text = "Delete", UseVisualStyleBackColor = true };
        btnClear = new Button { Location = new Point(370, 560), Name = "btnClear", Size = new Size(90, 34), Text = "Clear", UseVisualStyleBackColor = true };
        btnBack = new Button { Location = new Point(485, 560), Name = "btnBack", Size = new Size(90, 34), Text = "Back", UseVisualStyleBackColor = true };
        dgvRecords = new DataGridView { Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, Location = new Point(405, 20), Name = "dgvRecords", Size = new Size(650, 520), ReadOnly = true, AllowUserToAddRows = false, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells, RowHeadersWidth = 51 };
        SuspendLayout();
        Controls.AddRange(new Control[] { txtEventIdLabel, txtTypeLabel, txtDateLabel, txtTimeLabel, txtStatusLabel, txtEventId, txtType, txtDate, txtTime, txtStatus, btnAdd, btnUpdate, btnDelete, btnClear, btnBack, dgvRecords });
        ClientSize = new Size(1080, 630); MinimumSize = new Size(900, 580); Name = "AddEvent"; StartPosition = FormStartPosition.CenterScreen; Text = "Event Management";
        ResumeLayout(false); PerformLayout();
    }
    private Label txtEventIdLabel;
    private TextBox txtEventId;
    private Label txtTypeLabel;
    private TextBox txtType;
    private Label txtDateLabel;
    private TextBox txtDate;
    private Label txtTimeLabel;
    private TextBox txtTime;
    private Label txtStatusLabel;
    private TextBox txtStatus;
    private Button btnAdd;
    private Button btnUpdate;
    private Button btnDelete;
    private Button btnClear;
    private Button btnBack;
    private DataGridView dgvRecords;
}
