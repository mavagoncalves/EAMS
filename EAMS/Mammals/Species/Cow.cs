using System.Collections.Generic;

namespace EAMS.Mammals.Species
{
    /// <summary>
    /// Concrete class representing a Cow.
    /// Inherits from Mammal and adds milk production tracking.
    /// </summary>
    public class Cow : Mammal
    {
        private double milkProduction;

        /// <summary>
        /// Default constructor.
        /// </summary>
        public Cow() : base() { }

        /// <summary>
        /// Gets or sets the daily milk production in liters.
        /// </summary>
        public double MilkProduction
        {
            get => milkProduction;
            set => milkProduction = value >= 0 ? value : 0;
        }

        /// <summary>
        /// Returns the lifespan of a Cow.
        /// </summary>
        public override int GetAverageLifeSpan()
        {
            return 18; // Cows live around 15-20 years
        }

        /// <summary>
        /// Returns a dictionary of the Cows daily food.
        /// </summary>
        public override Dictionary<string, string> DailyFoodRequirement()
        {
            Dictionary<string, string> foodDict = new Dictionary<string, string>();
            foodDict.Add("Morning", "10 pounds of Hay");
            foodDict.Add("Lunch", "15 pounds of Grass");
            foodDict.Add("Evening", "10 pounds of silage");
            return foodDict;
        }

        /// <summary>
        /// Returns a queue of upcoming events for the cow.
        /// </summary>
        public override Queue<string> GetUpcomingEvents()
        {
            Queue<string> events = new Queue<string>();
            events.Enqueue("09:00 - Morning stroll");
            events.Enqueue("12:00 - Lunch and rest");
            events.Enqueue("19:00 - Clean up and brushing");
            return events;
        }

        /// <summary>
        /// Returns all data including milk production levels.
        /// </summary>
        public override string ToString()
        {
            return $"{base.ToString()}\nMilk Production: {milkProduction}L";
        }
    }
}
