namespace MarriageEvent_ADBMS_Project;

public partial class AddClient : Form
{
    public AddClient()
    {
        InitializeComponent();
        CrudForm.Attach(this, "client", new[] { ("client_id", "int", true), ("name", "string", true), ("phone", "string", true), ("address", "string", false), ("family_details", "string", false) }, new TextBox[] { txtClientId, txtName, txtPhone, txtAddress, txtFamilyDetails }, dgvRecords, btnAdd, btnUpdate, btnDelete, btnClear, btnBack);
    }
}
