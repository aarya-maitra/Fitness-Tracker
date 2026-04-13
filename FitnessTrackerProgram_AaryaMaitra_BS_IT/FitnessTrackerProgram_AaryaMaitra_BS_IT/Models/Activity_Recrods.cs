using System;


namespace FitnessTrackerProgram_AaryaMaitra_BS_IT.Models
{
    public class Activity_Recrods
    {
        private DateTime date;
          public DateTime Date { get => date; set=>date=value; } //encapsulating date and time

        private Fitness_Activity activity;
          public Fitness_Activity Activity { get => activity; set => activity = value; } //encapsulating activity

        private double metric1Value;
          public double Metric1Value { get => metric1Value; set => metric1Value = value; } //encapsulating metric 1 value 

        private double metric2Value;
          public double Metric2Value { get => metric2Value; set => metric2Value = value; } //encapsulating metric 2 value

        private double metric3Value;
          public double Metric3Value { get => metric3Value; set => metric3Value = value; } //encapsulating metric 3 value

        private double calorieBurned;
          public double CalorieBurned { get => calorieBurned; set => calorieBurned = value; } //encapsulating calories burned

        private double duration;
          public double Duration { get => duration; set => duration = value; } // encapsulting duration

        public Activity_Recrods()
        {
            date = DateTime.Now;
        }
    }
}
