using EAMS.AnimalsGen;

namespace EAMS.Reptiles
{
    /// <summary>
    /// Intermediate base class for all reptiles.
    /// Manages traits common to cold-blooded species like body length.
    /// </summary>
    public abstract class Reptile : Animal
    {
        private double bodyLength;
        private bool livesInWater;

        /// <summary>
        /// Default constructor.
        /// </summary>
        public Reptile() : base() { }

        /// <summary>
        /// Gets or sets the length of the reptile's body.
        /// </summary>
        public double BodyLength
        {
            get => bodyLength;
            set => bodyLength = value >= 0 ? value : 0;
        }

        /// <summary>
        /// Gets or sets whether the reptile is aquatic.
        /// </summary>
        public bool LivesInWater
        {
            get => livesInWater;
            set => livesInWater = value;
        }

        /// <summary>
        /// Overriding the virtual method from the Animal class.
        /// we set a default of 14 hours.
        /// </summary>
        public override void SetSleepTime()
        {
            this.SleepTime = 14;
        }

        /// <summary>
        /// Returns general and reptile-specific information.
        /// </summary>
        public override string ToString()
        {
            string waterStatus = livesInWater ? "Yes" : "No";
            return $"{base.ToString()}\nLength: {bodyLength}\nLives in Water: {waterStatus}\nSleep Time: {SleepTime} hours";
        }
    }
}