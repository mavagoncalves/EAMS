using System.Collections.Generic;

namespace EAMS.Insects.Species
{
    /// <summary>
    /// Concrete class representing a Butterfly.
    /// Inherits from Insect and adds wing color traits.
    /// </summary>
    public class Butterfly : Insect
    {
        private string wingColor;

        public Butterfly() : base() { }

        /// <summary>
        /// Gets or sets the main color of the butterfly's wings.
        /// </summary>
        public string WingColor
        {
            get => wingColor;
            set => wingColor = !string.IsNullOrEmpty(value) ? value : "Unknown";
        }

        /// <summary>
        /// Returns the lifespan of a butterfly.
        /// </summary>
        public override int GetAverageLifeSpan()
        {
            return 1;// Lifespan is usually weeks/months, represented as <1 year
        }

        /// <summary>
        /// Returns a dictionary of the butterflies daily food.
        /// </summary>
        public override Dictionary<string, string> DailyFoodRequirement()
        {
            Dictionary<string, string> foodDict = new Dictionary<string, string>();
            foodDict.Add("All Day", "Nectar substitute and fruit slices");
            return foodDict;
        }

        /// <summary>
        /// Returns a queue of upcoming events for the butterfly.
        /// </summary>
        public override Queue<string> GetUpcomingEvents()
        {
            Queue<string> events = new Queue<string>();
            events.Enqueue("09:00 - Check greenhouse temperature and humidity");
            events.Enqueue("12:00 - Replace fruit feeding stations");
            return events;
        }

        public override string ToString()
        {
            return $"{base.ToString()}\nWing Color: {wingColor}";
        }
    }
}
