using EAMS.Insects.Species;

namespace EAMS.Insects
{
    /// <summary>
    /// Factory class responsible for creating instances of Insect species.
    /// </summary>
    public static class InsectFactory
    {
        /// <summary>
        /// Creates a concrete insect object based on the selected species.
        /// Returns the object as an Insect base type.
        /// </summary>
        /// <param name="species">The species of insect to create.</param>
        /// <returns>A new instance of a specific Insect subclass.</returns>
        public static Insect CreateInsect(InsectSpecies species)
        {
            Insect insect = null;

            switch (species)
            {
                case InsectSpecies.Butterfly:
                    insect = new Butterfly();
                    break;
                case InsectSpecies.Bee:
                    insect = new Bee();
                    break;
            }

            return insect;
        }
    }
}
