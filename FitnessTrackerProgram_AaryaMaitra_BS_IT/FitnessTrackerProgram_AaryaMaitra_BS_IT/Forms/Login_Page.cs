using FitnessTrackerProgram_AaryaMaitra_BS_IT.Utilities;
using System;
using System.Windows.Forms;
using System.Drawing;

namespace FitnessTrackerProgram_AaryaMaitra_BS_IT.Forms
{
    public partial class Login_Page : Form
    {
        public Login_Page()
        {
            InitializeComponent();
            ApplyColourScheme();
            Resize += Login_Page_Resize;
            CenterPanel();
            CheckFirstTimeRun();
        }

        private void CheckFirstTimeRun()
        {
            if (!Account_Manager.HasRegisteredUsers())
            {
                lblStatus.Text = "Welcome! Please register your first account.";
                lblStatus.ForeColor = Color.Green;
            }
            else
            {
                lblStatus.Text = "Welcome! register or login to continue";
                lblStatus.ForeColor = Color.Blue;
            }
        }

        private void CenterPanel()
        {
            loginPanel.Left = (ClientSize.Width - loginPanel.Width) / 2;
            loginPanel.Top = (ClientSize.Height - loginPanel.Height) / 2;
        }

        private void Login_Page_Resize(object sender, EventArgs e)
        {
            CenterPanel();
        }

        private void ApplyColourScheme()
        {
            lblStatus.ForeColor = Color.FromArgb(230, 80, 90);
            btnLogin.BackColor = Color.FromArgb(0, 150, 255);
            btnRegister.BackColor = Color.FromArgb(60, 210, 120);
            txtUsername.BackColor = Color.FromArgb(255, 235, 255);
            txtPassword.BackColor = Color.FromArgb(255, 235, 255);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            lblStatus.Text = "";

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblStatus.Text = "Please enter both username and password";
                lblStatus.ForeColor = Color.Red;
                txtUsername.Focus();
                return;
            }

            if (Account_Manager.LoginUser(username, password, out string errorMessage))
            {
                lblStatus.Text = "LOGIN SUCCESSFUL!";
                lblStatus.ForeColor = Color.Green;

                var currentUser = Account_Manager.CurrentUser;
                double totalCaloriesToday = currentUser.GetTotalCaloriesToday();
                double goal = currentUser.CalorieGoal;

                // If calories burned >= goal, allow resetting goal on next login
                if (goal > 0 && totalCaloriesToday >= goal)
                {
                    // Reset calorie goal to 0 to prompt user to set again
                    currentUser.CalorieGoal = 0;
                    Account_Manager.Store_Users();
                }

                // Show SetUpWeight only if weight or calorie goal is zero (new user or after goal reset)
                if (currentUser.Weight <= 0 || currentUser.CalorieGoal <= 0)
                {
                    using (var weightForm = new SetUpWeight())
                        weightForm.ShowDialog();
                }

                // Do NOT clear activities; keep cumulative calorie tracking
                // Account_Manager.CurrentUser.ActivityHistory.Clear();

                this.Hide();
                new Dashboard().Show();
            }
            else
            {
                lblStatus.Text = errorMessage;
                lblStatus.ForeColor = Color.Red;
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }


        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (var regForm = new RegistrationForm())
                regForm.ShowDialog();

            CheckFirstTimeRun();
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            txtUsername.BackColor = Color.FromArgb(255, 235, 255);
            if (!string.IsNullOrEmpty(txtUsername.Text))
                lblStatus.Text = "";
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            txtPassword.BackColor = Color.FromArgb(255, 235, 255);
            if (!string.IsNullOrEmpty(txtPassword.Text))
                lblStatus.Text = "";
        }

        private void Login_Page_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }
}
