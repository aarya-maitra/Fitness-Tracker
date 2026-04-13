using FitnessTrackerProgram_AaryaMaitra_BS_IT.Models;
using FitnessTrackerProgram_AaryaMaitra_BS_IT.Utilities;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FitnessTrackerProgram_AaryaMaitra_BS_IT.Forms
{
    public partial class Dashboard : Form
    {
        private double percentage = 0;
        private Fitness_Activity selectedActivity;
        public Dashboard()
        {
            InitializeComponent();
            numMetric1.Maximum = 100000;
            ApplyColourScheme(); //applies colour scheme to the form
            Resize += Login_Page_Resize;
            CenterPanel();
            welcome.Text = $"Welcome, {Account_Manager.CurrentUser.Username}"; //text on top of the form
            LoadActivities();
            UpdateProgress(); //updates the activity and clorie progress of the user
        }
        private void CenterPanel()
        {
            // sets the panel to be in the centre reagradless of size of window
            panelDashboard.Left = (ClientSize.Width - panelDashboard.Width) / 2;
            panelDashboard.Top = (ClientSize.Height - panelDashboard.Height) / 2;
        }

        private void Login_Page_Resize(object sender, EventArgs e)
        {
            CenterPanel();
        }
        private void ApplyColourScheme()
        {
            btnAddActivity.BackColor = Color.FromArgb(0,150,255); //Add activity button colour
            btnLogout.BackColor = Color.FromArgb(0,150,255); //logout button colour 


        }
        private void LoadActivities()
        {
            comboBox1.Items.Clear();
            foreach (var activity in Fitness_Activity.GetAllActivities())
            {
                comboBox1.Items.Add(activity);
            }
            comboBox1.DisplayMember = "Name";

        }
        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void btnAddActivity_Click(object sender, EventArgs e)
        {
            if (selectedActivity == null)
            {
                lblStatus.Text = "Please select an activity to calculate calories for";
                lblStatus.ForeColor = Color.Red;
                return;
            }

            
            
             double metric1 = (double)numMetric1.Value; double metric2 = (double)numMetric2.Value; double metric3 = (double)numMetric3.Value;

            double calories = Calorie_Calculator.CalorieCalculator(
                selectedActivity,
                Account_Manager.CurrentUser.Weight,
                metric2,
                metric1,metric2,metric3  
                );
            Account_Manager.AddActivityRecord(new Activity_Recrods
            {
                Activity = selectedActivity,
                Metric1Value = metric1, Metric2Value = metric2, Metric3Value = metric3,
                Duration = metric2,
                CalorieBurned = calories,
                Date = DateTime.Now
            });

            lstActivities.Items.Add($"{selectedActivity.Name}: {calories:F0} cal");
            UpdateProgress();
            lblStatus.Text = $"Entered values have been recorded Calories: {calories:F0}";
            lblStatus.ForeColor = System.Drawing.Color.Green;

        }

        private void UpdateProgress() //status bar under the activity selction for updating user with the calorie count accomplised from the goal
        {
            double todayCalories = Account_Manager.CurrentUser.GetTotalCaloriesToday();
            double goal = Account_Manager.CurrentUser.CalorieGoal;
            lblProgessToday.Text = $"Today: {todayCalories:F0} / {goal:F0} cal";
            if (todayCalories >= goal)
            {
                lblProgessToday.Text = "GOAL ACHEIVED";
                lblProgessToday.ForeColor = Color.Blue; 
            }


            else
            { lblProgessToday.ForeColor = Color.Red; }
          
                
        }


        private void btnLogout_Click(object sender, EventArgs e) //logout button 
        {
            //window closes on logout
            Account_Manager.Logout();
            Close();
            new Login_Page().Show(); //opens the login page again for new user 
        }


        // changes the metric lables acording to the activity choosen
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) //updates the user with calorie and activity progress
        {
            selectedActivity = (Fitness_Activity)comboBox1.SelectedItem;
            if (selectedActivity != null)
            {
                lblMetric1.Text = selectedActivity.Metric1Name; //metric 1
                lblMetric2.Text = selectedActivity.Metric2Name; //metric 2
                lblMetric3.Text = selectedActivity.Metric3Name; //metric 3
            }
            else
            {
                lblMetric1.Text = ""; // keeps it blank
                lblMetric2.Text = ""; // keeps it blank
                lblMetric3.Text = ""; // keeps it blank
            }
        }

        private void lstActivities_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

      
    }
}
