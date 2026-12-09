using System.Collections.Generic;

namespace EAMS.Reptiles.Species
{
    /// <summary>
    /// Concrete class representing a Turtle.
    /// Inherits from Reptile and adds shell characteristics.
    /// </summary>
    public class Turtle : Reptile
    {
        private double shellWidth;

        /// <summary>
        /// Default constructor.
        /// </summary>
        public Turtle() : base() { }

        /// <summary>
        /// Gets or sets the width of the turtle's shell.
        /// </summary>
        public double ShellWidth
        {
            get => shellWidth;
            set => shellWidth = value >= 0 ? value : 0;
        }

        /// <summary>
        /// Returns the lifespan of a turtle.
        /// </summary>
        public override int GetAverageLifeSpan()
        {
            return 80;
        }

        /// <summary>
        /// Returns a dictionary of the turtles daily food.
        /// </summary>
        public override Dictionary<string, string> DailyFoodRequirement()
        {
            Dictionary<string, string> foodDict = new Dictionary<string, string>();
            foodDict.Add("Morning", "Leafy greens and vegetables");
            foodDict.Add("Afternoon", "Turtle protein pellets");
            return foodDict;
        }

        /// <summary>
        /// Returns a queue of upcoming events for the turtle.
        /// </summary>
        public override Queue<string> GetUpcomingEvents()
        {
            Queue<string> events = new Queue<string>();
            events.Enqueue("10:00 - Clean water filter");
            events.Enqueue("13:00 - Shell health inspection");
            return events;
        }

        /// <summary>
        /// Returns all data including shell width.
        /// </summary>
        public override string ToString()
        {
            return $"{base.ToString()}\nShell Width: {shellWidth}";
        }
    }
}
