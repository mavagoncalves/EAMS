using EAMS.AnimalsGen;

namespace EAMS.Insects
{
    /// <summary>
    /// Intermediate base class for all insects.
    /// Manages traits common to invertebrates like having wings or toxicity.
    /// </summary>
    public abstract class Insect : Animal
    {
        private bool isPoisonous;

        /// <summary>
        /// Default constructor.
        /// </summary>
        public Insect() : base() { }

        /// <summary>
        /// Gets or sets whether the insect is poisonous.
        /// </summary>
        public bool IsPoisonous
        {
            get => isPoisonous;
            set => isPoisonous = value;
        }

        /// <summary>
        /// Overriding the virtual method from the Animal class.
        /// </summary>
        public override void SetSleepTime()
        {
            this.SleepTime = 5;
        }

        /// <summary>
        /// Returns general and insect-specific information.
        /// </summary>
        public override string ToString()
        {
            string poisonStatus = isPoisonous ? "Yes" : "No";
            return $"{base.ToString()}\nIs Poisonous: {poisonStatus}\nSleep Time: {SleepTime} hours";
        }
    }
}
