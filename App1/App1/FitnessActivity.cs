using System;

namespace App1
{
    // Data model representing a fitness activity
    public class FitnessActivity
    {
        // Primary key (by convention)
        public int ActivityId { get; set; }

        // Name/title of the activity (e.g., "Running", "Squats")
        public string Title { get; set; }

        // Duration in minutes
        public int DurationInMinutes { get; set; }

        // Calories burned
        public int CaloriesBurned { get; set; }

        // Date of the activity
        public DateTime ActivityDate { get; set; }

        // Completion status
        public bool IsCompleted { get; set; }
    }
}
