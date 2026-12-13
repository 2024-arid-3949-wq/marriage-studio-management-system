namespace MarriageEvent_ADBMS_Project;

public partial class DashboardForm : Form
{
    public DashboardForm() : this("", "") { }
    public DashboardForm(string user, string role)
    {
        InitializeComponent();
        lblWelcome.Text = $"Welcome, {user}    |    Role: {role}";
        btnClients.Click += (_, _) => OpenForm(new AddClient());
        btnEvents.Click += (_, _) => OpenForm(new AddEvent());
        btnHalls.Click += (_, _) => OpenForm(new AddHall());
        btnVendors.Click += (_, _) => OpenForm(new AddVendor());
        btnBookings.Click += (_, _) => OpenForm(new Booking());
        btnServices.Click += (_, _) => OpenForm(new ServiceForm());
        btnLogout.Click += (_, _) => Close();
    }
    private void OpenForm(Form form) { using (form) form.ShowDialog(this); }
}
