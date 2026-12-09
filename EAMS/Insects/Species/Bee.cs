using System.Collections.Generic;

namespace EAMS.Insects.Species
{
    /// <summary>
    /// Concrete class representing a Bee.
    /// Inherits from Insect and adds honey production status.
    /// </summary>
    public class Bee : Insect
    {
        private bool makesHoney;

        public Bee() : base() { }

        /// <summary>
        /// Gets or sets whether this bee species produces honey.
        /// </summary>
        public bool MakesHoney
        {
            get => makesHoney;
            set => makesHoney = value;
        }

        /// <summary>
        /// Returns the lifespan of a bee.
        /// </summary>
        public override int GetAverageLifeSpan()
        {
            return 1; // Queens can live a few years, workers a few weeks
        }

        /// <summary>
        /// Returns a dictionary of the bee daily food.
        /// </summary>
        public override Dictionary<string, string> DailyFoodRequirement()
        {
            Dictionary<string, string> foodDict = new Dictionary<string, string>();
            foodDict.Add("All Day", "Pollen and sugar syrup");
            return foodDict;
        }

        /// <summary>
        /// Returns a queue of upcoming events for the bee.
        /// </summary>
        public override Queue<string> GetUpcomingEvents()
        {
            Queue<string> events = new Queue<string>();
            events.Enqueue("07:00 - Hive health inspection");
            events.Enqueue("16:00 - Prepare for honey collection");
            return events;
        }

        public override string ToString()
        {
            string honeyStatus = makesHoney ? "Yes" : "No";
            return $"{base.ToString()}\nMakes Honey: {honeyStatus}";
        }
    }
}
