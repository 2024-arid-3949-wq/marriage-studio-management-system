namespace MarriageEvent_ADBMS_Project;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        lblTitle = new Label(); lblUsername = new Label(); lblPassword = new Label();
        txtUsername = new TextBox(); txtPassword = new TextBox(); btnLogin = new Button();
        SuspendLayout();
        lblTitle.AutoSize = false; lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold); lblTitle.Location = new Point(30, 25); lblTitle.Size = new Size(440, 60); lblTitle.Text = "MARRIAGE EVENT MANAGEMENT SYSTEM"; lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        lblUsername.AutoSize = true; lblUsername.Location = new Point(85, 120); lblUsername.Text = "Username";
        txtUsername.Location = new Point(85, 145); txtUsername.Name = "txtUsername"; txtUsername.Size = new Size(350, 27);
        lblPassword.AutoSize = true; lblPassword.Location = new Point(85, 190); lblPassword.Text = "Password";
        txtPassword.Location = new Point(85, 215); txtPassword.Name = "txtPassword"; txtPassword.Size = new Size(350, 27); txtPassword.UseSystemPasswordChar = true;
        btnLogin.Location = new Point(85, 270); btnLogin.Name = "btnLogin"; btnLogin.Size = new Size(350, 40); btnLogin.Text = "Login"; btnLogin.UseVisualStyleBackColor = true;
        Controls.AddRange(new Control[] { lblTitle, lblUsername, txtUsername, lblPassword, txtPassword, btnLogin });
        AcceptButton = btnLogin; AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(520, 350); FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; Name = "Form1"; StartPosition = FormStartPosition.CenterScreen; Text = "Login";
        ResumeLayout(false); PerformLayout();
    }
    private Label lblTitle, lblUsername, lblPassword;
    private TextBox txtUsername, txtPassword;
    private Button btnLogin;
}
