using System.Collections.Generic;

namespace EAMS.Mammals.Species
{
    /// <summary>
    /// Concrete class representing a Dog
    /// Inherits from Mammal and adds species-specific properties
    /// </summary>
    public class Dog : Mammal
    {
        private string breed;

        public Dog() : base() { }

        public string Breed
        {
            get => breed;
            set => breed = !string.IsNullOrEmpty(value) ? value : "Mixed";
        }

        /// <summary>
        /// Returns the lifespan of a Dog.
        /// </summary>
        public override int GetAverageLifeSpan()
        {
            return 12; // Dogs live around 10-13 years
        }

        /// <summary>
        /// Returns a dictionary of the Dogs daily food.
        /// </summary>
        public override Dictionary<string, string> DailyFoodRequirement()
        {
            Dictionary<string, string> foodDict = new Dictionary<string, string>();
            foodDict.Add("Morning", "1 cup of dry dog food");
            foodDict.Add("Lunch", "1 dental chew bone");
            foodDict.Add("Evening", "1 cup of wet meat chunks");
            return foodDict;
        }

        /// <summary>
        /// Returns a queue of upcoming events for the Dog.
        /// </summary>
        public override Queue<string> GetUpcomingEvents()
        {
            Queue<string> events = new Queue<string>();
            events.Enqueue("08:00 - Morning Walk");
            events.Enqueue("12:00 - Training Session");
            events.Enqueue("18:00 - Evening Park Visit");
            return events;
        }

        /// <summary>
        /// Final string representation including ID, General, Category, and Species data[cite: 146, 588].
        /// </summary>
        public override string ToString()
        {
            return $"{base.ToString()}\nBreed: {breed}";
        }
    }
}