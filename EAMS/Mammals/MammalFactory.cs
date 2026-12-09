using EAMS.Mammals.Species;

namespace EAMS.Mammals
{
    /// <summary>
    /// Factory class responsible for creating instances of Mammal species.
    /// </summary>
    public static class MammalFactory
    {
        /// <summary>
        /// Creates a concrete mammal object based on the selected species.
        /// Returns the object as a Mammal base type.
        /// </summary>
        /// <param name="species">The species of mammal to create.</param>
        /// <returns>A new instance of a specific Mammal subclass.</returns>
        public static Mammal CreateMammal(MammalSpecies species)
        {
            Mammal mammal = null;

            switch (species)
            {
                case MammalSpecies.Dog:
                    mammal = new Dog();
                    break;
                case MammalSpecies.Cat:
                    mammal = new Cat();
                    break;
                case MammalSpecies.Cow:
                    mammal = new Cow();
                    break;
                case MammalSpecies.Horse:
                    mammal = new Horse();
                    break;
            }

            return mammal;
        }
    }
}
