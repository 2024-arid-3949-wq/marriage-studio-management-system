namespace MarriageEvent_ADBMS_Project;

partial class AddClient
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        txtClientIdLabel = new Label { AutoSize = true, Location = new Point(24, 24), Name = "txtClientIdLabel", Size = new Size(130, 20), Text = "Client ID *" };
        txtNameLabel = new Label { AutoSize = true, Location = new Point(24, 82), Name = "txtNameLabel", Size = new Size(130, 20), Text = "Name *" };
        txtPhoneLabel = new Label { AutoSize = true, Location = new Point(24, 140), Name = "txtPhoneLabel", Size = new Size(130, 20), Text = "Phone *" };
        txtAddressLabel = new Label { AutoSize = true, Location = new Point(24, 198), Name = "txtAddressLabel", Size = new Size(130, 20), Text = "Address" };
        txtFamilyDetailsLabel = new Label { AutoSize = true, Location = new Point(24, 256), Name = "txtFamilyDetailsLabel", Size = new Size(130, 20), Text = "Family Details" };
        txtClientId = new TextBox { Location = new Point(160, 20), Name = "txtClientId", Size = new Size(220, 27), TabIndex = 0 };
        txtName = new TextBox { Location = new Point(160, 78), Name = "txtName", Size = new Size(220, 27), TabIndex = 1 };
        txtPhone = new TextBox { Location = new Point(160, 136), Name = "txtPhone", Size = new Size(220, 27), TabIndex = 2 };
        txtAddress = new TextBox { Location = new Point(160, 194), Name = "txtAddress", Size = new Size(220, 27), TabIndex = 3 };
        txtFamilyDetails = new TextBox { Location = new Point(160, 252), Name = "txtFamilyDetails", Size = new Size(220, 27), TabIndex = 4 };
        btnAdd = new Button { Location = new Point(25, 560), Name = "btnAdd", Size = new Size(90, 34), Text = "Add", UseVisualStyleBackColor = true };
        btnUpdate = new Button { Location = new Point(140, 560), Name = "btnUpdate", Size = new Size(90, 34), Text = "Update", UseVisualStyleBackColor = true };
        btnDelete = new Button { Location = new Point(255, 560), Name = "btnDelete", Size = new Size(90, 34), Text = "Delete", UseVisualStyleBackColor = true };
        btnClear = new Button { Location = new Point(370, 560), Name = "btnClear", Size = new Size(90, 34), Text = "Clear", UseVisualStyleBackColor = true };
        btnBack = new Button { Location = new Point(485, 560), Name = "btnBack", Size = new Size(90, 34), Text = "Back", UseVisualStyleBackColor = true };
        dgvRecords = new DataGridView { Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, Location = new Point(405, 20), Name = "dgvRecords", Size = new Size(650, 520), ReadOnly = true, AllowUserToAddRows = false, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells, RowHeadersWidth = 51 };
        SuspendLayout();
        Controls.AddRange(new Control[] { txtClientIdLabel, txtNameLabel, txtPhoneLabel, txtAddressLabel, txtFamilyDetailsLabel, txtClientId, txtName, txtPhone, txtAddress, txtFamilyDetails, btnAdd, btnUpdate, btnDelete, btnClear, btnBack, dgvRecords });
        ClientSize = new Size(1080, 630); MinimumSize = new Size(900, 580); Name = "AddClient"; StartPosition = FormStartPosition.CenterScreen; Text = "Client Management";
        ResumeLayout(false); PerformLayout();
    }
    private Label txtClientIdLabel;
    private TextBox txtClientId;
    private Label txtNameLabel;
    private TextBox txtName;
    private Label txtPhoneLabel;
    private TextBox txtPhone;
    private Label txtAddressLabel;
    private TextBox txtAddress;
    private Label txtFamilyDetailsLabel;
    private TextBox txtFamilyDetails;
    private Button btnAdd;
    private Button btnUpdate;
    private Button btnDelete;
    private Button btnClear;
    private Button btnBack;
    private DataGridView dgvRecords;
}
