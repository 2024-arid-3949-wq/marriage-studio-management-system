namespace MarriageEvent_ADBMS_Project;

public partial class AddVendor : Form
{
    public AddVendor()
    {
        InitializeComponent();
        CrudForm.Attach(this, "vendor", new[] { ("vendor_id", "int", true), ("name", "string", true), ("type", "string", true), ("phone", "string", true), ("details", "string", false) }, new TextBox[] { txtVendorId, txtName, txtType, txtPhone, txtDetails }, dgvRecords, btnAdd, btnUpdate, btnDelete, btnClear, btnBack);
    }
}
