using FitnessTrackerProgram_AaryaMaitra_BS_IT.Models;
using System;

namespace FitnessTrackerProgram_AaryaMaitra_BS_IT.Utilities
{
    public static class Calorie_Calculator
    {
        public static double CalorieCalculator(Fitness_Activity activity, double weight, double duration, double metric1, double metric2, double metric3)
        {
            switch (activity.Name.ToLower())
            {
                case "walking":
                    return (activity.METValue * 3.5 * weight / 200) * metric3 + (metric1 * 0.04) + (metric2 * weight * 0.5); // formula for calculating walking calories
                case "swimming":
                    return (metric1 * 0.2) + (metric2 * 5) + ((metric3 - 60) * 0.1); // formula for calculating swimming calories 

                case "running":
                    return (activity.METValue * 3.5 * weight / 200) * metric2 + (metric3 * 2); //formula for calculating running calories 

                case "strength training":
                    return (metric1 * 5) + (metric2 * 4) + (metric3 * 1.5); // formula for calculating strength training calories

                case "yoga":
                    return (activity.METValue * 3.5 * weight / 200) * metric1 * (metric2 / 10.0) + (metric3 * 0.5); // formula for yopga calories 

                case "cycling":
                    return (activity.METValue * 3.5 * weight / 200) * metric2 + (metric1 * 4.0) + (metric3 * 2.5);// formula for cycling calories
                default:
                    return (activity.METValue * 3.5 * weight/200) * duration; // default calorie calculator 
            }
        }

    }
}
