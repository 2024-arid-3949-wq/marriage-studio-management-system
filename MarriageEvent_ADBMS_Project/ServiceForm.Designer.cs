namespace MarriageEvent_ADBMS_Project;

partial class ServiceForm
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        txtServiceIdLabel = new Label { AutoSize = true, Location = new Point(24, 24), Name = "txtServiceIdLabel", Size = new Size(130, 20), Text = "Service ID *" };
        txtNameLabel = new Label { AutoSize = true, Location = new Point(24, 82), Name = "txtNameLabel", Size = new Size(130, 20), Text = "Service Name *" };
        txtPriceLabel = new Label { AutoSize = true, Location = new Point(24, 140), Name = "txtPriceLabel", Size = new Size(130, 20), Text = "Price *" };
        txtDetailsLabel = new Label { AutoSize = true, Location = new Point(24, 198), Name = "txtDetailsLabel", Size = new Size(130, 20), Text = "Details" };
        txtServiceId = new TextBox { Location = new Point(160, 20), Name = "txtServiceId", Size = new Size(220, 27), TabIndex = 0 };
        txtName = new TextBox { Location = new Point(160, 78), Name = "txtName", Size = new Size(220, 27), TabIndex = 1 };
        txtPrice = new TextBox { Location = new Point(160, 136), Name = "txtPrice", Size = new Size(220, 27), TabIndex = 2 };
        txtDetails = new TextBox { Location = new Point(160, 194), Name = "txtDetails", Size = new Size(220, 27), TabIndex = 3 };
        btnAdd = new Button { Location = new Point(25, 560), Name = "btnAdd", Size = new Size(90, 34), Text = "Add", UseVisualStyleBackColor = true };
        btnUpdate = new Button { Location = new Point(140, 560), Name = "btnUpdate", Size = new Size(90, 34), Text = "Update", UseVisualStyleBackColor = true };
        btnDelete = new Button { Location = new Point(255, 560), Name = "btnDelete", Size = new Size(90, 34), Text = "Delete", UseVisualStyleBackColor = true };
        btnClear = new Button { Location = new Point(370, 560), Name = "btnClear", Size = new Size(90, 34), Text = "Clear", UseVisualStyleBackColor = true };
        btnBack = new Button { Location = new Point(485, 560), Name = "btnBack", Size = new Size(90, 34), Text = "Back", UseVisualStyleBackColor = true };
        dgvRecords = new DataGridView { Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, Location = new Point(405, 20), Name = "dgvRecords", Size = new Size(650, 520), ReadOnly = true, AllowUserToAddRows = false, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells, RowHeadersWidth = 51 };
        SuspendLayout();
        Controls.AddRange(new Control[] { txtServiceIdLabel, txtNameLabel, txtPriceLabel, txtDetailsLabel, txtServiceId, txtName, txtPrice, txtDetails, btnAdd, btnUpdate, btnDelete, btnClear, btnBack, dgvRecords });
        ClientSize = new Size(1080, 630); MinimumSize = new Size(900, 580); Name = "ServiceForm"; StartPosition = FormStartPosition.CenterScreen; Text = "Service Management";
        ResumeLayout(false); PerformLayout();
    }
    private Label txtServiceIdLabel;
    private TextBox txtServiceId;
    private Label txtNameLabel;
    private TextBox txtName;
    private Label txtPriceLabel;
    private TextBox txtPrice;
    private Label txtDetailsLabel;
    private TextBox txtDetails;
    private Button btnAdd;
    private Button btnUpdate;
    private Button btnDelete;
    private Button btnClear;
    private Button btnBack;
    private DataGridView dgvRecords;
}
