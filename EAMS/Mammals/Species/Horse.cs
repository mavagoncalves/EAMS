using System.Collections.Generic;

namespace EAMS.Mammals.Species
{
    /// <summary>
    /// Concrete class representing a Horse.
    /// Inherits from Mammal and adds racing/working status.
    /// </summary>
    public class Horse : Mammal
    {
        private bool isTrained;

        /// <summary>
        /// Default constructor.
        /// </summary>
        public Horse() : base() { }

        /// <summary>
        /// Gets or sets whether the horse has completed training.
        /// </summary>
        public bool IsTrained
        {
            get => isTrained;
            set => isTrained = value;
        }

        /// <summary>
        /// Returns the lifespan of a Horse.
        /// </summary>
        public override int GetAverageLifeSpan()
        {
            return 27; // Horses live around 25-30 years
        }

        /// <summary>
        /// Returns a dictionary of the horses daily food.
        /// </summary>
        public override Dictionary<string, string> DailyFoodRequirement()
        {
            Dictionary<string, string> foodDict = new Dictionary<string, string>();
            foodDict.Add("Morning", "5 pounds of grass");
            foodDict.Add("Lunch", "5 pounds of grass");
            foodDict.Add("Evening", "5 pounds of hay");
            return foodDict;
        }

        /// <summary>
        /// Returns a queue of upcoming events for the Horse.
        /// </summary>
        public override Queue<string> GetUpcomingEvents()
        {
            Queue<string> events = new Queue<string>();
            events.Enqueue("10:00 - Check-up");
            events.Enqueue("12:00 - Stroll");
            events.Enqueue("15:00 - Jump practice");
            events.Enqueue("18:00 - Resting time");
            events.Enqueue("20:00 - Brushing");
            return events;
        }

        /// <summary>
        /// Returns all data including training status.
        /// </summary>
        public override string ToString()
        {
            string trainedStatus = isTrained ? "Yes" : "No";
            return $"{base.ToString()}\nIs Trained: {trainedStatus}";
        }
    }
}
