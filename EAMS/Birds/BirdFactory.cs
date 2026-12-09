using EAMS.Birds.Species;

namespace EAMS.Birds
{
    /// <summary>
    /// Factory class responsible for creating instances of Bird species.
    /// </summary>
    public static class BirdFactory
    {
        /// <summary>
        /// Creates a concrete bird object based on the selected species.
        /// Returns the object as a Bird base type.
        /// </summary>
        /// <param name="species">The species of bird to create.</param>
        /// <returns>A new instance of a specific Bird subclass.</returns>
        public static Bird CreateBird(BirdSpecies species)
        {
            Bird bird = null;

            switch (species)
            {
                case BirdSpecies.Falcon:
                    bird = new Falcon();
                    break;
                case BirdSpecies.Pigeon:
                    bird = new Pigeon();
                    break;
            }

            return bird;
        }
    }
}
