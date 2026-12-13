using Microsoft.Data.SqlClient;

namespace MarriageEvent_ADBMS_Project;

public partial class Form1 : Form
{
    public Form1() { InitializeComponent(); btnLogin.Click += Login; Shown += (_, _) => CheckDatabase(); }

    private void CheckDatabase()
    {
        try { Db.EnsureLogin(); }
        catch (Exception ex) { MessageBox.Show("Cannot connect to MarriageEvent. Verify SQL Server instance and database.\n\n" + ex.Message, "Connection error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void Login(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
        { MessageBox.Show("Enter both username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        try
        {
            using var c = Db.Open();
            using var cmd = new SqlCommand("SELECT TOP 1 username, [role] FROM dbo.[users] WHERE username=@u AND [password]=@p", c);
            cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim()); cmd.Parameters.AddWithValue("@p", txtPassword.Text);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) { MessageBox.Show("Invalid username or password.", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtPassword.Clear(); txtPassword.Focus(); return; }
            string user = Convert.ToString(r["username"]) ?? txtUsername.Text.Trim();
            string role = r["role"] == DBNull.Value ? "User" : Convert.ToString(r["role"]) ?? "User";
            r.Close();
            Hide(); using (var dashboard = new DashboardForm(user, role)) dashboard.ShowDialog();
            Close();
        }
        catch (Exception ex) { MessageBox.Show("Login failed because the database could not be accessed.\n\n" + ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
