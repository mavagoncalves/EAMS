using System.Collections.Generic;

namespace EAMS.Mammals.Species
{
    /// <summary>
    /// Concrete class for Cats.
    /// </summary>
    public class Cat : Mammal
    {
        private string furColor;
        private bool isPurebred;

        /// <summary>
        /// Default constructor.
        /// </summary>
        public Cat() : base() { }

        /// <summary>
        /// Gets or sets the color of the cat's fur.
        /// </summary>
        public string FurColor
        {
            get => furColor;
            set => furColor = !string.IsNullOrEmpty(value) ? value : "Unknown";
        }

        /// <summary>
        /// Gets or sets the breed purity status.
        /// </summary>
        public bool IsPurebred
        {
            get => isPurebred;
            set => isPurebred = value;
        }

        /// <summary>
        /// Returns the lifespan of a Cat.
        /// </summary>
        public override int GetAverageLifeSpan()
        {
            return 15; // Cats live around 12-16 years
        }

        /// <summary>
        /// Returns a dictionary of the cats daily food.
        /// </summary>
        public override Dictionary<string, string> DailyFoodRequirement()
        {
            Dictionary<string, string> foodDict = new Dictionary<string, string>();
            foodDict.Add("Morning", "1 cup of dry cat food");
            foodDict.Add("Lunch", "1 can of tuna");
            foodDict.Add("Evening", "1 cup of warm milk and sardines");
            return foodDict;
        }

        /// <summary>
        /// Returns a queue of upcoming events for the Cat.
        /// </summary>
        public override Queue<string> GetUpcomingEvents()
        {
            Queue<string> events = new Queue<string>();
            events.Enqueue("10:00 - Hunting mice");
            events.Enqueue("14:00 - Nap time");
            events.Enqueue("20:00 - Fur brushing");
            return events;
        }
        /// <summary>
        /// Returns all data including fur and breed status.
        /// </summary>
        public override string ToString()
        {
            return $"{base.ToString()}\nFur Color: {furColor}\nIs Purebred: {isPurebred}";
        }
    }
}

