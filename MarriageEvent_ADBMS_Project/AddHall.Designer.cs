namespace MarriageEvent_ADBMS_Project;

partial class AddHall
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        txtHallIdLabel = new Label { AutoSize = true, Location = new Point(24, 24), Name = "txtHallIdLabel", Size = new Size(130, 20), Text = "Hall ID *" };
        txtNameLabel = new Label { AutoSize = true, Location = new Point(24, 82), Name = "txtNameLabel", Size = new Size(130, 20), Text = "Hall Name *" };
        txtCapacityLabel = new Label { AutoSize = true, Location = new Point(24, 140), Name = "txtCapacityLabel", Size = new Size(130, 20), Text = "Capacity *" };
        txtLocationLabel = new Label { AutoSize = true, Location = new Point(24, 198), Name = "txtLocationLabel", Size = new Size(130, 20), Text = "Location *" };
        txtPriceLabel = new Label { AutoSize = true, Location = new Point(24, 256), Name = "txtPriceLabel", Size = new Size(130, 20), Text = "Price *" };
        txtHallId = new TextBox { Location = new Point(160, 20), Name = "txtHallId", Size = new Size(220, 27), TabIndex = 0 };
        txtName = new TextBox { Location = new Point(160, 78), Name = "txtName", Size = new Size(220, 27), TabIndex = 1 };
        txtCapacity = new TextBox { Location = new Point(160, 136), Name = "txtCapacity", Size = new Size(220, 27), TabIndex = 2 };
        txtLocation = new TextBox { Location = new Point(160, 194), Name = "txtLocation", Size = new Size(220, 27), TabIndex = 3 };
        txtPrice = new TextBox { Location = new Point(160, 252), Name = "txtPrice", Size = new Size(220, 27), TabIndex = 4 };
        btnAdd = new Button { Location = new Point(25, 560), Name = "btnAdd", Size = new Size(90, 34), Text = "Add", UseVisualStyleBackColor = true };
        btnUpdate = new Button { Location = new Point(140, 560), Name = "btnUpdate", Size = new Size(90, 34), Text = "Update", UseVisualStyleBackColor = true };
        btnDelete = new Button { Location = new Point(255, 560), Name = "btnDelete", Size = new Size(90, 34), Text = "Delete", UseVisualStyleBackColor = true };
        btnClear = new Button { Location = new Point(370, 560), Name = "btnClear", Size = new Size(90, 34), Text = "Clear", UseVisualStyleBackColor = true };
        btnBack = new Button { Location = new Point(485, 560), Name = "btnBack", Size = new Size(90, 34), Text = "Back", UseVisualStyleBackColor = true };
        dgvRecords = new DataGridView { Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, Location = new Point(405, 20), Name = "dgvRecords", Size = new Size(650, 520), ReadOnly = true, AllowUserToAddRows = false, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells, RowHeadersWidth = 51 };
        SuspendLayout();
        Controls.AddRange(new Control[] { txtHallIdLabel, txtNameLabel, txtCapacityLabel, txtLocationLabel, txtPriceLabel, txtHallId, txtName, txtCapacity, txtLocation, txtPrice, btnAdd, btnUpdate, btnDelete, btnClear, btnBack, dgvRecords });
        ClientSize = new Size(1080, 630); MinimumSize = new Size(900, 580); Name = "AddHall"; StartPosition = FormStartPosition.CenterScreen; Text = "Hall Management";
        ResumeLayout(false); PerformLayout();
    }
    private Label txtHallIdLabel;
    private TextBox txtHallId;
    private Label txtNameLabel;
    private TextBox txtName;
    private Label txtCapacityLabel;
    private TextBox txtCapacity;
    private Label txtLocationLabel;
    private TextBox txtLocation;
    private Label txtPriceLabel;
    private TextBox txtPrice;
    private Button btnAdd;
    private Button btnUpdate;
    private Button btnDelete;
    private Button btnClear;
    private Button btnBack;
    private DataGridView dgvRecords;
}
