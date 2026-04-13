using FitnessTrackerProgram_AaryaMaitra_BS_IT.Utilities;
using System;
using System.Windows.Forms;
using System.Drawing;

namespace FitnessTrackerProgram_AaryaMaitra_BS_IT.Forms
{
    public partial class SetUpWeight : Form
    {
        public SetUpWeight()
        {
            InitializeComponent();
            ApplyColourScheme();
            Resize += Login_Page_Resize;
            CenterPanel();
            Calorie_Goal_Adjustment();
        }
        private void CenterPanel()
        {
            SetUpWeightPanel.Left = (ClientSize.Width - SetUpWeightPanel.Width) / 2;
            SetUpWeightPanel.Top = (ClientSize.Height - SetUpWeightPanel.Height) / 2;
        }

        private void Login_Page_Resize(object sender, EventArgs e)
        {
            CenterPanel();
        }
        private void ApplyColourScheme()
        {
            btnSave.ForeColor = Color.FromArgb(60, 210, 120);
        }

        private void Calorie_Goal_Adjustment()
        {
            numCalorieGoal.Minimum = 1;
            numCalorieGoal.Maximum = 10000;
            numCalorieGoal.Increment = 1;
            numCalorieGoal.ResetText();
            numWeight.Minimum = 1;
            numWeight.Maximum = 1000;
            numWeight.Increment = 0.5M;
            numWeight.DecimalPlaces = 1;
            numWeight.ResetText();
        }
        private void SetUpWeight_Load(object sender, EventArgs e)
        { }

        private void label1_Click(object sender, EventArgs e)
        { }

        private void btnSave_Click(object sender, EventArgs e)
        {
            double weight = (double)numWeight.Value;
            double goal = (double)numCalorieGoal.Value;
            if (weight <= 0 || goal <= 0)
            {
                MessageBox.Show("Please enter valid weight and calorie goal");
                return;
            }

            Account_Manager.CurrentUser.Weight = weight;
            Account_Manager.CurrentUser.CalorieGoal = goal;
            Account_Manager.Store_Users();

            // Clear today's activity records so progress resets to 0 for the new goal
            Account_Manager.CurrentUser.ActivityHistory.RemoveAll(a => a.Date.Date == DateTime.Today);
            Account_Manager.SaveUserActivities(Account_Manager.CurrentUser);

            MessageBox.Show("Your weight and calorie goal has been set SUCCESSFULLY");
            Close();
        }

    }
}
