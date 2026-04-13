using FitnessTrackerProgram_AaryaMaitra_BS_IT.Utilities;
using System;
using System.Windows.Forms;
using System.Drawing;

namespace FitnessTrackerProgram_AaryaMaitra_BS_IT.Forms
{
    public partial class RegistrationForm : Form
    {
        public RegistrationForm()
        {
            InitializeComponent();
            ApplyColourScheme();
            Resize += Login_Page_Resize;
            CenterPanel();
        }

        private void CenterPanel()
        {
            panelRF.Left = (ClientSize.Width - panelRF.Width) / 2;
            panelRF.Top = (ClientSize.Height - panelRF.Height) / 2;
        }

        private void Login_Page_Resize(object sender, EventArgs e)
        {
            CenterPanel();
        }

        private void ApplyColourScheme()
        {
            lblStatusRF.ForeColor = Color.FromArgb(230, 80, 90);
            btnRegisterRF.ForeColor = Color.FromArgb(60, 210, 120);
            txtUsernameR.BackColor = Color.FromArgb(255, 235, 255);
            txtPasswordR.BackColor = Color.FromArgb(255, 235, 255);
            ConfirmPassword.BackColor = Color.FromArgb(255, 235, 255);
        }

        private void RegisterRF_Click(object sender, EventArgs e)
        {
            string username = txtUsernameR.Text.Trim();
            string password = txtPasswordR.Text;
            string confirm = ConfirmPassword.Text;
            lblStatusRF.Text = "";

            if (string.IsNullOrWhiteSpace(username))
            {
                lblStatusRF.Text = "Username is mandatory.";
                lblStatusRF.ForeColor = Color.Red;
                txtUsernameR.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(password))
            {
                lblStatusRF.Text = "Password is mandatory.";
                lblStatusRF.ForeColor = Color.Red;
                txtPasswordR.Focus();
                return;
            }
            if (password != confirm)
            {
                lblStatusRF.Text = "Passwords do not match.";
                lblStatusRF.ForeColor = Color.Red;
                ConfirmPassword.Clear();
                ConfirmPassword.Focus();
                return;
            }

            if (Account_Manager.RegisterUser(username, password, out string errorMessage))
            {
                lblStatusRF.Text = "Registration SUCCESSFUL!";
                lblStatusRF.ForeColor = Color.Green;
                MessageBox.Show("Registration complete! You can now login.",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtUsernameR.Clear();
                txtPasswordR.Clear();
                ConfirmPassword.Clear();
                Close();
            }
            else
            {
                lblStatusRF.Text = errorMessage;
                lblStatusRF.ForeColor = Color.Red;
            }
        }

        private void btnViewDatabase_Click(object sender, EventArgs e)
        {
            int userCount = Account_Manager.GetUserCount();
            MessageBox.Show($"Total registered users: {userCount}",
                            "User Count", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    





private void RPassword_Click(object sender, EventArgs e)
        { }

        private void RegistrationForm_Load(object sender, EventArgs e)
        { }

        private void lblStatusRF_Click(object sender, EventArgs e)
        { }
    }
}
