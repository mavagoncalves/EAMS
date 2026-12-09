using System.Collections.Generic;

namespace EAMS.Birds.Species
{
    /// <summary>
    /// Concrete class representing a Falcon.
    /// Inherits from Bird and adds hunting speed.
    /// </summary>
    public class Falcon : Bird
    {
        private double diveSpeed;

        /// <summary>
        /// Default constructor.
        /// </summary>
        public Falcon() : base() { }

        /// <summary>
        /// Gets or sets the diving speed of the falcon.
        /// </summary>
        public double DiveSpeed
        {
            get => diveSpeed;
            set => diveSpeed = value >= 0 ? value : 0;
        }

        /// <summary>
        /// Returns the lifespan of a falcon.
        /// </summary>
        public override int GetAverageLifeSpan()
        {
            return 15;
        }

        /// <summary>
        /// Returns a dictionary of the falcon daily food.
        /// </summary>
        public override Dictionary<string, string> DailyFoodRequirement()
        {
            Dictionary<string, string> foodDict = new Dictionary<string, string>();
            foodDict.Add("Morning", "Fresh quail meat");
            foodDict.Add("Evening", "Vitamin-dusted meat scraps");
            return foodDict;
        }

        /// <summary>
        /// Returns a queue of upcoming events for the falcon.
        /// </summary>
        public override Queue<string> GetUpcomingEvents()
        {
            Queue<string> events = new Queue<string>();
            events.Enqueue("09:00 - Flight and hunting training");
            events.Enqueue("15:00 - Beak and talon inspection");
            return events;
        }

        /// <summary>
        /// Returns all data including dive speed.
        /// </summary>
        public override string ToString()
        {
            return $"{base.ToString()}\nDive Speed: {diveSpeed}";
        }
    }
}
