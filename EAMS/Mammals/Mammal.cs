using EAMS.AnimalsGen;

namespace EAMS.Mammals
{
    /// <summary>
    /// Intermediate base class for all mammals
    /// Adds attributes specific to the Mammal category
    /// </summary>
    public abstract class Mammal : Animal
    {
        private int numOfTeeth;
        private double tailLength;

        /// <summary>
        /// Constructor for Mammal-specific properties
        /// </summary>
        public Mammal() : base() { }

        public int NumOfTeeth
        {
            get => numOfTeeth;
            set => numOfTeeth = value >= 0 ? value : 0;
        }

        public double TailLength
        {
            get => tailLength;
            set => tailLength = value >= 0 ? value : 0;
        }

        /// <summary>
        /// Overriding the virtual method from the Animal class.
        /// we set a default of 8 hours.
        /// </summary>
        public override void SetSleepTime()
        {
            this.SleepTime = 8;
        }

        /// <summary>
        /// Extends the base ToString with mammal-specific data.
        /// </summary>
        public override string ToString()
        {
            return $"{base.ToString()}\nTeeth: {numOfTeeth}\nTail Length: {tailLength}\nSleep Time: {SleepTime} hours";
        }
    }
}
