using System;
using System.Collections.Generic;
using System.Linq;



namespace FitnessTrackerProgram_AaryaMaitra_BS_IT.Models
{
    public class User
    {
        //encapsulating username
        private string username; 
        public string Username { get => username; set => username = value; } 
        //encapsulating password 
        private string password; 
        public string Password { get => password; set => password = value; }
        //encapuslating weight
        private double weight;
        public double Weight { get => weight; set => weight = value; }
        //encapsulating calorie goal
        private double calorieGoal;
          public double CalorieGoal { get => calorieGoal; set => calorieGoal = value; }
        //encapsulating user's activitty history 
        private List<Activity_Recrods> activityHistory;
          public List<Activity_Recrods> ActivityHistory { get => activityHistory; set => activityHistory = value; }

       
       //public datatime for resgistration 
        public DateTime RegistrationDate { get; set; }

        public User ()
        {
            //helps to store activity records according to data
            activityHistory = new List<Activity_Recrods> ();
            RegistrationDate = DateTime.Now;
        }

        // validation rule for username 
        public static bool IsValidUsername (string username)
        {
            if (string.IsNullOrEmpty(username)) 
                return false;
            foreach (char c  in username)
            {
                if(!char.IsLetterOrDigit(c)) 
                    return false;
            }
            return true;
        }

        // validation rule for password 
        public static bool IsValidPassword (string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length != 12)
                return false;

            bool hasUpper = false, hasLower = false;
            foreach (char c in password)
            {
                if (char.IsUpper(c)) hasUpper = true; //password should contain uppercase
                if (char.IsLower(c)) hasLower = true; // password should contain lowercase
            }

            return hasUpper && hasLower;
        }

        //validation for adding activity
        public void AddActivity (Activity_Recrods activity)
        {
            if (activity !=null) activityHistory.Add (activity);
        }

        // adds the calories bunred in one session. adds calories one by one for the activities as the activities are entered
        public double GetTotalCaloriesToday()
        {
            return activityHistory.Where (a=> a.Date.Date == DateTime.Today).Sum(a => a.CalorieBurned);
        }
    }
}
