using EAMS.AnimalsGen;

namespace EAMS.Birds
{
    /// <summary>
    /// Intermediate base class for all birds.
    /// Manages traits common to avian species like wingspan.
    /// </summary>
    public abstract class Bird : Animal
    {
        private double wingSpan;

        /// <summary>
        /// Default constructor.
        /// </summary>
        public Bird() : base() { }

        /// <summary>
        /// Gets or sets the wingspan of the bird.
        /// </summary>
        public double WingSpan
        {
            get => wingSpan;
            set => wingSpan = value >= 0 ? value : 0;
        }

        /// <summary>
        /// Overriding the virtual method from the Animal class.
        /// we set a default of 10 hours.
        /// </summary>
        public override void SetSleepTime()
        {
            this.SleepTime = 10;
        }

        /// <summary>
        /// Returns general and bird-specific information.
        /// </summary>
        public override string ToString()
        {
            return $"{base.ToString()}\nWingspan: {wingSpan}\nSleep Time: {SleepTime} hours";
        }
    }
}
