namespace MarriageEvent_ADBMS_Project;

partial class Booking
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        txtBookingIdLabel = new Label { AutoSize = true, Location = new Point(24, 24), Name = "txtBookingIdLabel", Size = new Size(130, 20), Text = "Booking ID *" };
        txtEventIdLabel = new Label { AutoSize = true, Location = new Point(24, 82), Name = "txtEventIdLabel", Size = new Size(130, 20), Text = "Event ID *" };
        txtVendorIdLabel = new Label { AutoSize = true, Location = new Point(24, 140), Name = "txtVendorIdLabel", Size = new Size(130, 20), Text = "Vendor ID *" };
        txtHallIdLabel = new Label { AutoSize = true, Location = new Point(24, 198), Name = "txtHallIdLabel", Size = new Size(130, 20), Text = "Hall ID *" };
        txtEventDateLabel = new Label { AutoSize = true, Location = new Point(24, 256), Name = "txtEventDateLabel", Size = new Size(130, 20), Text = "Event Date (yyyy-MM-dd) *" };
        txtEventTimeLabel = new Label { AutoSize = true, Location = new Point(24, 314), Name = "txtEventTimeLabel", Size = new Size(130, 20), Text = "Event Time (HH:mm) *" };
        txtAdvancePaymentLabel = new Label { AutoSize = true, Location = new Point(24, 372), Name = "txtAdvancePaymentLabel", Size = new Size(130, 20), Text = "Advance Payment *" };
        txtRemainingPaymentLabel = new Label { AutoSize = true, Location = new Point(24, 430), Name = "txtRemainingPaymentLabel", Size = new Size(130, 20), Text = "Remaining Payment *" };
        txtBookingId = new TextBox { Location = new Point(160, 20), Name = "txtBookingId", Size = new Size(220, 27), TabIndex = 0 };
        txtEventId = new TextBox { Location = new Point(160, 78), Name = "txtEventId", Size = new Size(220, 27), TabIndex = 1 };
        txtVendorId = new TextBox { Location = new Point(160, 136), Name = "txtVendorId", Size = new Size(220, 27), TabIndex = 2 };
        txtHallId = new TextBox { Location = new Point(160, 194), Name = "txtHallId", Size = new Size(220, 27), TabIndex = 3 };
        txtEventDate = new TextBox { Location = new Point(160, 252), Name = "txtEventDate", Size = new Size(220, 27), TabIndex = 4 };
        txtEventTime = new TextBox { Location = new Point(160, 310), Name = "txtEventTime", Size = new Size(220, 27), TabIndex = 5 };
        txtAdvancePayment = new TextBox { Location = new Point(160, 368), Name = "txtAdvancePayment", Size = new Size(220, 27), TabIndex = 6 };
        txtRemainingPayment = new TextBox { Location = new Point(160, 426), Name = "txtRemainingPayment", Size = new Size(220, 27), TabIndex = 7 };
        btnAdd = new Button { Location = new Point(25, 560), Name = "btnAdd", Size = new Size(90, 34), Text = "Add", UseVisualStyleBackColor = true };
        btnUpdate = new Button { Location = new Point(140, 560), Name = "btnUpdate", Size = new Size(90, 34), Text = "Update", UseVisualStyleBackColor = true };
        btnDelete = new Button { Location = new Point(255, 560), Name = "btnDelete", Size = new Size(90, 34), Text = "Delete", UseVisualStyleBackColor = true };
        btnClear = new Button { Location = new Point(370, 560), Name = "btnClear", Size = new Size(90, 34), Text = "Clear", UseVisualStyleBackColor = true };
        btnBack = new Button { Location = new Point(485, 560), Name = "btnBack", Size = new Size(90, 34), Text = "Back", UseVisualStyleBackColor = true };
        dgvRecords = new DataGridView { Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, Location = new Point(405, 20), Name = "dgvRecords", Size = new Size(650, 520), ReadOnly = true, AllowUserToAddRows = false, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells, RowHeadersWidth = 51 };
        SuspendLayout();
        Controls.AddRange(new Control[] { txtBookingIdLabel, txtEventIdLabel, txtVendorIdLabel, txtHallIdLabel, txtEventDateLabel, txtEventTimeLabel, txtAdvancePaymentLabel, txtRemainingPaymentLabel, txtBookingId, txtEventId, txtVendorId, txtHallId, txtEventDate, txtEventTime, txtAdvancePayment, txtRemainingPayment, btnAdd, btnUpdate, btnDelete, btnClear, btnBack, dgvRecords });
        ClientSize = new Size(1080, 630); MinimumSize = new Size(900, 580); Name = "Booking"; StartPosition = FormStartPosition.CenterScreen; Text = "Booking Management";
        ResumeLayout(false); PerformLayout();
    }
    private Label txtBookingIdLabel;
    private TextBox txtBookingId;
    private Label txtEventIdLabel;
    private TextBox txtEventId;
    private Label txtVendorIdLabel;
    private TextBox txtVendorId;
    private Label txtHallIdLabel;
    private TextBox txtHallId;
    private Label txtEventDateLabel;
    private TextBox txtEventDate;
    private Label txtEventTimeLabel;
    private TextBox txtEventTime;
    private Label txtAdvancePaymentLabel;
    private TextBox txtAdvancePayment;
    private Label txtRemainingPaymentLabel;
    private TextBox txtRemainingPayment;
    private Button btnAdd;
    private Button btnUpdate;
    private Button btnDelete;
    private Button btnClear;
    private Button btnBack;
    private DataGridView dgvRecords;
}
