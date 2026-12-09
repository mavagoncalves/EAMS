using EAMS.AnimalsGen;

namespace EAMS
{
    /// <summary>
    /// Defines the mandatory properties and methods for all animal classes.
    /// </summary>
    public interface IAnimal
    {
        string Id { get; set; }
        string Name { get; set; }
        int Age { get; set; }
        GenderType Gender { get; set; }

        /// <summary>
        /// Returns a short string summary of the animal for the UI list box.
        /// </summary>
        string ToStringSummary();
    }
}