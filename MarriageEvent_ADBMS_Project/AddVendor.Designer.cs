namespace MarriageEvent_ADBMS_Project;

partial class AddVendor
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        txtVendorIdLabel = new Label { AutoSize = true, Location = new Point(24, 24), Name = "txtVendorIdLabel", Size = new Size(130, 20), Text = "Vendor ID *" };
        txtNameLabel = new Label { AutoSize = true, Location = new Point(24, 82), Name = "txtNameLabel", Size = new Size(130, 20), Text = "Vendor Name *" };
        txtTypeLabel = new Label { AutoSize = true, Location = new Point(24, 140), Name = "txtTypeLabel", Size = new Size(130, 20), Text = "Vendor Type *" };
        txtPhoneLabel = new Label { AutoSize = true, Location = new Point(24, 198), Name = "txtPhoneLabel", Size = new Size(130, 20), Text = "Phone *" };
        txtDetailsLabel = new Label { AutoSize = true, Location = new Point(24, 256), Name = "txtDetailsLabel", Size = new Size(130, 20), Text = "Details" };
        txtVendorId = new TextBox { Location = new Point(160, 20), Name = "txtVendorId", Size = new Size(220, 27), TabIndex = 0 };
        txtName = new TextBox { Location = new Point(160, 78), Name = "txtName", Size = new Size(220, 27), TabIndex = 1 };
        txtType = new TextBox { Location = new Point(160, 136), Name = "txtType", Size = new Size(220, 27), TabIndex = 2 };
        txtPhone = new TextBox { Location = new Point(160, 194), Name = "txtPhone", Size = new Size(220, 27), TabIndex = 3 };
        txtDetails = new TextBox { Location = new Point(160, 252), Name = "txtDetails", Size = new Size(220, 27), TabIndex = 4 };
        btnAdd = new Button { Location = new Point(25, 560), Name = "btnAdd", Size = new Size(90, 34), Text = "Add", UseVisualStyleBackColor = true };
        btnUpdate = new Button { Location = new Point(140, 560), Name = "btnUpdate", Size = new Size(90, 34), Text = "Update", UseVisualStyleBackColor = true };
        btnDelete = new Button { Location = new Point(255, 560), Name = "btnDelete", Size = new Size(90, 34), Text = "Delete", UseVisualStyleBackColor = true };
        btnClear = new Button { Location = new Point(370, 560), Name = "btnClear", Size = new Size(90, 34), Text = "Clear", UseVisualStyleBackColor = true };
        btnBack = new Button { Location = new Point(485, 560), Name = "btnBack", Size = new Size(90, 34), Text = "Back", UseVisualStyleBackColor = true };
        dgvRecords = new DataGridView { Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, Location = new Point(405, 20), Name = "dgvRecords", Size = new Size(650, 520), ReadOnly = true, AllowUserToAddRows = false, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells, RowHeadersWidth = 51 };
        SuspendLayout();
        Controls.AddRange(new Control[] { txtVendorIdLabel, txtNameLabel, txtTypeLabel, txtPhoneLabel, txtDetailsLabel, txtVendorId, txtName, txtType, txtPhone, txtDetails, btnAdd, btnUpdate, btnDelete, btnClear, btnBack, dgvRecords });
        ClientSize = new Size(1080, 630); MinimumSize = new Size(900, 580); Name = "AddVendor"; StartPosition = FormStartPosition.CenterScreen; Text = "Vendor Management";
        ResumeLayout(false); PerformLayout();
    }
    private Label txtVendorIdLabel;
    private TextBox txtVendorId;
    private Label txtNameLabel;
    private TextBox txtName;
    private Label txtTypeLabel;
    private TextBox txtType;
    private Label txtPhoneLabel;
    private TextBox txtPhone;
    private Label txtDetailsLabel;
    private TextBox txtDetails;
    private Button btnAdd;
    private Button btnUpdate;
    private Button btnDelete;
    private Button btnClear;
    private Button btnBack;
    private DataGridView dgvRecords;
}
