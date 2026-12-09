using System.Collections.Generic;

namespace EAMS.Reptiles.Species
{
    /// <summary>
    /// Concrete class representing a Lizard.
    /// Inherits from Reptile and adds tail regrowth status.
    /// </summary>
    public class Lizard : Reptile
    {
        private bool canRegrowTail;

        /// <summary>
        /// Default constructor.
        /// </summary>
        public Lizard() : base() { }

        /// <summary>
        /// Gets or sets whether this specific lizard species can regrow its tail.
        /// </summary>
        public bool CanRegrowTail
        {
            get => canRegrowTail;
            set => canRegrowTail = value;
        }

        /// <summary>
        /// Returns the lifespan of a lizard.
        /// </summary>
        public override int GetAverageLifeSpan()
        {
            return 12;
        }

        /// <summary>
        /// Returns a dictionary of the lizards daily food.
        /// </summary>
        public override Dictionary<string, string> DailyFoodRequirement()
        {
            Dictionary<string, string> foodDict = new Dictionary<string, string>();
            foodDict.Add("Morning", "Live crickets dusted with calcium");
            foodDict.Add("Evening", "Small salad mix");
            return foodDict;
        }

        /// <summary>
        /// Returns a queue of upcoming events for the Horse.
        /// </summary>
        public override Queue<string> GetUpcomingEvents()
        {
            Queue<string> events = new Queue<string>();
            events.Enqueue("08:00 - Mist enclosure for humidity");
            events.Enqueue("12:00 - Replace UVB bulb");
            return events;
        }

        /// <summary>
        /// Returns all data including tail regrowth ability.
        /// </summary>
        public override string ToString()
        {
            string regrowthStatus = canRegrowTail ? "Yes" : "No";
            return $"{base.ToString()}\nCan Regrow Tail: {regrowthStatus}";
        }
    }
}
