using EAMS.AnimalsGen;
using EAMS.Birds;
using EAMS.Birds.Species;
using EAMS.Insects;
using EAMS.Insects.Species;
using EAMS.Mammals;
using EAMS.Mammals.Species;
using EAMS.Reptiles;
using EAMS.Reptiles.Species;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace EAMS
{
    [XmlInclude(typeof(Mammal))]
    [XmlInclude(typeof(Reptile))]
    [XmlInclude(typeof(Bird))]
    [XmlInclude(typeof(Insect))]
    [XmlInclude(typeof(Dog))]
    [XmlInclude(typeof(Cat))]
    [XmlInclude(typeof(Cow))]
    [XmlInclude(typeof(Horse))]
    [XmlInclude(typeof(Snake))]
    [XmlInclude(typeof(Turtle))]
    [XmlInclude(typeof(Lizard))]
    [XmlInclude(typeof(Falcon))]
    [XmlInclude(typeof(Pigeon))]
    [XmlInclude(typeof(Butterfly))]
    [XmlInclude(typeof(Bee))]
    /// <summary>
    /// The abstract base class for all animals.
    /// Implements IAnimal to ensure mandatory properties exist.
    /// </summary>
    public abstract class Animal : IAnimal
    {
        // Fields
        private string id;
        private string name;
        private int age;
        private double weight;
        private GenderType gender;
        private string imagePath;
        private int sleepTime;

        /// <summary> Default constructor </summary>
        public Animal()
        {
            sleepTime = 0; // Default sleep time
        }

        // Interface Properties

        public string Id
        {
            get => id;
            set => id = value;
        }

        public string Name
        {
            get => name;
            set => name = !string.IsNullOrEmpty(value) ? value : "Unknown";
        }

        public int Age
        {
            get => age;
            set => age = value >= 0 ? value : 0;
        }

        public GenderType Gender
        {
            get => gender;
            set => gender = value;
        }

        // Other Properties

        public double Weight
        {
            get => weight;
            set => weight = value >= 0 ? value : 0;
        }

        public string ImagePath
        {
            get => imagePath;
            set => imagePath = value;
        }

        public int SleepTime
        {
            get => sleepTime;
            set => sleepTime = value;
        }


        /// <summary>
        /// Creates a formatted string for the ListBox (Id, Name, Age, Weight, Gender).
        /// </summary>
        public virtual string ToStringSummary()
        {
            return $"{Id,-8} {Name,-15} {Age,-5} {Weight,-6} {Gender}";
        }


        /// <summary>
        /// Virtual method to set sleep time. 
        /// Default is 0 (N/A). Subclasses can override this.
        /// </summary>
        public virtual void SetSleepTime()
        {
            this.sleepTime = 0;
        }

        /// <summary>
        /// Abstract method to get lifespan. 
        /// Every specific species MUST implement this.
        /// </summary>
        public abstract int GetAverageLifeSpan();

        /// <summary>
        /// Abstract method returning a dictionary of daily food.
        /// Key = Time of day, Value = Food description.
        /// </summary>
        public abstract Dictionary<string, string> DailyFoodRequirement();


        /// <summary>
        /// Abstract method returning a Queue of upcoming events 
        /// </summary>
        public abstract Queue<string> GetUpcomingEvents();


        public override string ToString()
        {
            return $"Name: {name}\nAge: {age}\nWeight: {weight}\nGender: {gender}";
        }
    }
}
