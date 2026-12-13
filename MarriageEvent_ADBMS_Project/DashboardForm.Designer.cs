namespace MarriageEvent_ADBMS_Project;

partial class DashboardForm
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        lblHeading = new Label(); lblWelcome = new Label();
        btnClients = new Button(); btnEvents = new Button(); btnHalls = new Button(); btnVendors = new Button(); btnBookings = new Button(); btnServices = new Button(); btnLogout = new Button();
        SuspendLayout();
        lblHeading.Font = new Font("Segoe UI", 17F, FontStyle.Bold); lblHeading.Location = new Point(25, 20); lblHeading.Size = new Size(690, 65); lblHeading.Text = "MARRIAGE EVENT MANAGEMENT SYSTEM"; lblHeading.TextAlign = ContentAlignment.MiddleCenter;
        lblWelcome.Location = new Point(25, 90); lblWelcome.Size = new Size(690, 30); lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
        int w=205,h=65; btnClients = MakeButton("Clients",40,150,w,h); btnEvents = MakeButton("Events",275,150,w,h); btnHalls = MakeButton("Halls",510,150,w,h);
        btnVendors = MakeButton("Vendors",40,245,w,h); btnBookings = MakeButton("Bookings",275,245,w,h); btnServices = MakeButton("Services",510,245,w,h);
        btnLogout = MakeButton("Logout",275,355,w,h);
        Controls.AddRange(new Control[] { lblHeading,lblWelcome,btnClients,btnEvents,btnHalls,btnVendors,btnBookings,btnServices,btnLogout });
        AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(740, 460); MinimumSize = new Size(756, 499); Name = "DashboardForm"; StartPosition = FormStartPosition.CenterScreen; Text = "Dashboard";
        ResumeLayout(false);
    }
    private static Button MakeButton(string text, int x, int y, int w, int h) { return new Button { Location = new Point(x,y), Size = new Size(w,h), Text = text, UseVisualStyleBackColor = true }; }
    private Label lblHeading, lblWelcome;
    private Button btnClients, btnEvents, btnHalls, btnVendors, btnBookings, btnServices, btnLogout;
}
