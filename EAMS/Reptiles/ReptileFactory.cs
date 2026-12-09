using EAMS.Reptiles.Species;

namespace EAMS.Reptiles
{
    /// <summary>
    /// Factory class responsible for creating instances of Reptile species.
    /// </summary>
    public static class ReptileFactory
    {
        /// <summary>
        /// Creates a concrete reptile object based on the selected species.
        /// Returns the object as a Reptile base type.
        /// </summary>
        /// <param name="species">The species of reptile to create.</param>
        /// <returns>A new instance of a specific Reptile subclass.</returns>
        public static Reptile CreateReptile(ReptileSpecies species)
        {
            Reptile reptile = null;

            switch (species)
            {
                case ReptileSpecies.Snake:
                    reptile = new Snake();
                    break;
                case ReptileSpecies.Turtle:
                    reptile = new Turtle();
                    break;
                case ReptileSpecies.Lizard:
                    reptile = new Lizard();
                    break;
            }

            return reptile;
        }
    }
}
