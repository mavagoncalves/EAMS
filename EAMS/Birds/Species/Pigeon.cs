using System.Collections.Generic;

namespace EAMS.Birds.Species
{
    /// <summary>
    /// Concrete class representing a Pigeon.
    /// Inherits from Bird and adds homing ability.
    /// </summary>
    public class Pigeon : Bird
    {
        private bool isHoming;

        /// <summary>
        /// Default constructor.
        /// </summary>
        public Pigeon() : base() { }

        /// <summary>
        /// Gets or sets whether the pigeon has homing abilities.
        /// </summary>
        public bool IsHoming
        {
            get => isHoming;
            set => isHoming = value;
        }

        /// <summary>
        /// Returns the lifespan of a pigeon.
        /// </summary>
        public override int GetAverageLifeSpan()
        {
            return 5;
        }

        /// <summary>
        /// Returns a dictionary of the pigeon daily food.
        /// </summary>
        public override Dictionary<string, string> DailyFoodRequirement()
        {
            Dictionary<string, string> foodDict = new Dictionary<string, string>();
            foodDict.Add("Morning", "Mixed seed and grain");
            foodDict.Add("Afternoon", "Fresh water refill");
            return foodDict;
        }

        /// <summary>
        /// Returns a queue of upcoming events for the Cat.
        /// </summary>
        public override Queue<string> GetUpcomingEvents()
        {
            Queue<string> events = new Queue<string>();
            events.Enqueue("08:00 - Release for morning flight");
            events.Enqueue("18:00 - Secure the coop for the night");
            return events;
        }

        /// <summary>
        /// Returns all data including homing ability.
        /// </summary>
        public override string ToString()
        {
            string homingStatus = isHoming ? "Yes" : "No";
            return $"{base.ToString()}\nIs Homing: {homingStatus}";
        }
    }
}
