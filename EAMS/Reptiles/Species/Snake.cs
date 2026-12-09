using System.Collections.Generic;

namespace EAMS.Reptiles.Species
{
    /// <summary>
    /// Concrete class for Snakes.
    /// </summary>
    public class Snake : Reptile
    {
        private double speed;

        /// <summary>
        /// Default constructor.
        /// </summary>
        public Snake() : base() { }

        /// <summary>
        /// Gets or sets the slithering speed of the snake.
        /// </summary>
        public double Speed
        {
            get => speed;
            set => speed = value >= 0 ? value : 0;
        }

        /// <summary>
        /// Returns the lifespan of a snake.
        /// </summary>
        public override int GetAverageLifeSpan()
        {
            return 15;
        }

        /// <summary>
        /// Returns a dictionary of the snakes daily food.
        /// </summary>
        public override Dictionary<string, string> DailyFoodRequirement()
        {
            Dictionary<string, string> foodDict = new Dictionary<string, string>();
            foodDict.Add("Morning", "Fresh water refill");
            foodDict.Add("Weekly", "1 thawed frozen mouse");
            return foodDict;
        }

        /// <summary>
        /// Returns a queue of upcoming events for the Snake.
        /// </summary>
        public override Queue<string> GetUpcomingEvents()
        {
            Queue<string> events = new Queue<string>();
            events.Enqueue("09:00 - Check heat mat temperature");
            events.Enqueue("14:00 - Inspect skin for shedding");
            return events;
        }

        /// <summary>
        /// Returns all data including speed.
        /// </summary>
        public override string ToString()
        {
            return $"{base.ToString()}\nSpeed: {speed}";
        }
    }
}
