using System;
using System.Collections.Generic;

namespace FitnessTrackerProgram_AaryaMaitra_BS_IT.Models
{
    public class Fitness_Activity
    {
        private string ExerciseName;
        private double metValue;
        private string metric1Name;
        private string metric2Name;
        private string metric3Name;

        public Fitness_Activity(string name, string metric1, string metric2, string metric3, double metValue)
        {
            ExerciseName = name;
            this.metValue = metValue;
            metric1Name = metric1;
            metric2Name = metric2;
            metric3Name = metric3;

        }
        public string Name
        {
            get => ExerciseName; set => ExerciseName = value; // encapsulation of exercise name and conditions for changing metric names according to the activity
        }
        public double METValue
        {
            get => metValue; set => metValue = value; //encapsulation of METvalue 
        }

        public string Metric1Name // encapsualtion of metric 1 name and conditions for changing metric names according to the activity
        {
            get
            {
                string activity = ExerciseName.ToLower();
                if (activity == "walking") 
                    return "Steps";
                else if (activity == "strength training") 
                    return "Number of Sets";
                else if (activity == "yoga") 
                    return "Session Duration (mins)";
                else if (activity == "running") 
                    return "Distance (km)";
                else if (activity == "cycling") 
                    return "Distance (km)";
                return metric1Name;
            }
            set { metric1Name = value; }

        }
        public string Metric2Name //encapsulation of metric 2 name and conditions for changing metric names according to the activity
        {
            get
            {
                string activity = ExerciseName.ToLower();
                if (activity == "walking") 
                    return "Distance (km)";
                else if (activity == "swimming") 
                    return "Time (mins)";
                else if (activity == "strength training") 
                    return "Time (mins)";
                else if (activity == "yoga") 
                    return "Intensity (1-10)";
                else if (activity == "running") 
                    return "Time (mins)";
                else if (activity == "cycling") 
                    return "Time (mins)";
                else return metric2Name;
            }
            set { metric2Name = value; }
        }

        public string Metric3Name
        {
            get
            {
                string activity = ExerciseName.ToLower(); // encapsulating metric 3 name and conditions for changing metric names according to tehh activity
                if (activity == "walking") 
                    return "Time (mins)";
                else if (activity == "swimming") 
                    return "Average Heart Rate";
                else if (activity == "strength training") 
                    return "Weight (kg)";
                else if (activity == "yoga") 
                    return "Heart Rate";
                else if (activity == "running") 
                    return "Average Speed (km/min)";
                else if (activity == "cycling") 
                    return "Average Speed (km/h)";
                else return metric3Name;
            }
            set { metric3Name = value; }
        }

        //used for calculations of the calories burned. includes MET values and the metrics according to the actvity selected
        public static List<Fitness_Activity> GetAllActivities()
        {
            return new List<Fitness_Activity>
            {
                new Fitness_Activity("Walking", "Steps", "Distance (km)", "Time (mins)", 3.5),
                new Fitness_Activity("Swimming", "Number of Laps", "Time (mins)", "Average Heart Rate", 6.0),
                new Fitness_Activity("Running", "Distance (km)", "Time (mins)", "Average Speed (km/min)", 9.8),
                new Fitness_Activity("Strength Training", "Number of Sets", "Time (mins)", "Weight (kg)", 3.5),
                new Fitness_Activity("Yoga", "Session Duration (mins)", "Intensity (1-10)", "Heart Rate", 2.5),
                new Fitness_Activity("Cycling", "Distance (km)", "Time (mins)", "Average Speed (km/h)", 8.0)
            };
        }
    }
}
