using EAMS.AnimalsGen;
using EAMS.Birds;
using EAMS.Birds.Species;
using EAMS.Insects;
using EAMS.Insects.Species;
using EAMS.Mammals;
using EAMS.Mammals.Species;
using EAMS.Reptiles;
using EAMS.Reptiles.Species;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace EAMS
{
    /// <summary>
    /// Manages a collection of Animal objects.
    /// Inherits basic list operations from the generic ListManager.
    /// </summary>
    public class AnimalManager : ListManager<Animal>
    {
        // counter to generate unique IDs
        private static int startID = 100;

        /// <summary>
        /// Generates and assigns a unique ID to the animal based on its category.
        /// </summary>
        /// <param name="animal">The animal to assign an ID to.</param>
        public void SetNewID(Animal animal)
        {
            if (animal != null)
            {
                // Determine the prefix based on the animal's category
                string prefix = "A"; // Default for Animal

                if (animal is Mammal) prefix = "M";
                else if (animal is Reptile) prefix = "R";
                else if (animal is Bird) prefix = "B";
                else if (animal is Insect) prefix = "I";

                // Combine prefix and the counter, then increment counter
                animal.Id = prefix + startID.ToString();
                startID++;
            }
        }

        /// <summary>
        /// Retrieves a summary string for every animal currently in the list.
        /// </summary>
        /// <returns>An array of formatted strings for the ListBox.</returns>
        public string[] ToStringSummaryAllAnimals()
        {
            // Create an array the exact size of our current list
            string[] summaryArray = new string[Count];

            // Loop through all items using the Count and GetAt() methods inherited from ListManager
            for (int i = 0; i < Count; i++)
            {
                Animal animal = GetAt(i);
                if (animal != null)
                {
                    summaryArray[i] = animal.ToStringSummary();
                }
            }

            return summaryArray;
        }

        /// <summary>
        /// Helper method to extract the underlying items into a standard List for LINQ queries.
        /// </summary>
        
        public List<Animal> GetAnimalList()
        {
            List<Animal> animals = new List<Animal>();
            for (int i = 0; i < Count; i++) animals.Add(GetAt(i));
            return animals;
        }

        // LINQ DATA QUERIES 

        /// <summary>
        /// Calculates basic statistics (Average Age).
        /// </summary>
        /// <returns>The average age of all animals, or 0 if the list is empty.</returns>
        public double GetAverageAge()
        {
            var animals = GetAnimalList();
            if (animals.Count == 0) return 0;

            // Query Syntax
            var averageAge = (from a in animals
                              select a.Age).Average();

            return averageAge;
        }

        /// <summary>
        /// Sorts animals by two properties (Name alphabetically, then Age).
        /// </summary>
        /// <returns>A sorted list of animals.</returns>
        public List<Animal> SortAnimalsByNameAndAge()
        {
            // Query Syntax
            var sortedAnimals = from a in GetAnimalList()
                                orderby a.Name ascending, a.Age ascending
                                select a;

            return sortedAnimals.ToList();
        }

        /// <summary>
        /// Filters animals to find only those within a specified age range.
        /// </summary>
        /// <returns>A filtered list of animals.</returns>
        public List<Animal> FilterByAgeRange(int minAge, int maxAge)
        {
            var filteredAnimals = from a in GetAnimalList()
                                  where a.Age >= minAge && a.Age <= maxAge
                                  select a;

            return filteredAnimals.ToList();
        }

        /// <summary>
        /// Searches for a specific animal based on its unique ID.
        /// </summary>
        /// <param name="id">The unique identifier to search for.</param>
        /// <returns>The matching Animal object, or null if not found.</returns>
        public Animal SearchById(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;

            var searchResult = from a in GetAnimalList()
                               where a.Id.Equals(id, StringComparison.OrdinalIgnoreCase)
                               select a;

            return searchResult.FirstOrDefault();
        }

        /// <summary>
        /// Validates the list before saving. 
        /// Scans for duplicate entries
        /// </summary>
        /// <exception cref="DuplicateAnimalException">Thrown if a duplicate is detected.</exception>
        public void ValidateBeforeSave()
        {
            var animals = GetAnimalList();

            var duplicates = from a in animals
                             group a by new { a.Name, Type = a.GetType() } into grouped
                             where grouped.Count() > 1
                             select grouped;

            // If any groups have more than 1 item, we have a duplicate
            if (duplicates.Any())
            {
                var dupAnimal = duplicates.First().First();

                // Throw the custom exception
                throw new DuplicateAnimalException($"Duplicate found! You cannot save multiple {dupAnimal.GetType().Name}s named '{dupAnimal.Name}'.");
            }
        }

        /// <summary>
        /// lossless text file export. Saves all general, category, and species data.
        /// </summary>
        public bool SaveAsText(string fileName)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(fileName))
                {
                    foreach (Animal a in GetAnimalList())
                    {
                        // Save general data
                        string line = $"{a.GetType().Name},{a.Id},{a.Name},{a.Age},{a.Weight},{a.Gender},{a.ImagePath}";

                        // Save Category and Species specific data dynamically
                        if (a is Mammal m)
                        {
                            line += $",{m.NumOfTeeth},{m.TailLength}";
                            if (m is Dog d) line += $",{d.Breed}";
                            else if (m is Cat c) line += $",{c.FurColor},{c.IsPurebred}";
                            else if (m is Cow cow) line += $",{cow.MilkProduction}";
                            else if (m is Horse h) line += $",{h.IsTrained}";
                        }
                        else if (a is Reptile r)
                        {
                            line += $",{r.BodyLength},{r.LivesInWater}";
                            if (r is Snake s) line += $",{s.Speed}";
                            else if (r is Turtle t) line += $",{t.ShellWidth}";
                            else if (r is Lizard l) line += $",{l.CanRegrowTail}";
                        }
                        else if (a is Bird b)
                        {
                            line += $",{b.WingSpan}";
                            if (b is Falcon f) line += $",{f.DiveSpeed}";
                            else if (b is Pigeon p) line += $",{p.IsHoming}";
                        }
                        else if (a is Insect i)
                        {
                            line += $",{i.IsPoisonous}";
                            if (i is Butterfly bf) line += $",{bf.WingColor}";
                            else if (i is Bee bee) line += $",{bee.MakesHoney}";
                        }

                        writer.WriteLine(line);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to save text file: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Fully lossless text file import. Reconstructs polymorphic objects.
        /// </summary>
        public bool LoadFromText(string fileName)
        {
            try
            {
                if (!File.Exists(fileName)) return false;

                DeleteAll(); // Clear current list before loading

                using (StreamReader reader = new StreamReader(fileName))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split(',');
                        if (parts.Length < 7) continue;

                        string speciesName = parts[0];
                        Animal a = CreateAnimalFromString(speciesName);
                        if (a == null) continue;

                        //  Load general data
                        a.Id = parts[1];
                        a.Name = parts[2];
                        a.Age = int.Parse(parts[3]);
                        a.Weight = double.Parse(parts[4]);
                        a.Gender = (GenderType)Enum.Parse(typeof(GenderType), parts[5]);
                        a.ImagePath = parts[6];

                        // Load specific data
                        if (a is Mammal m && parts.Length >= 9)
                        {
                            m.NumOfTeeth = int.Parse(parts[7]);
                            m.TailLength = double.Parse(parts[8]);
                            if (m is Dog d && parts.Length >= 10) d.Breed = parts[9];
                            else if (m is Cat c && parts.Length >= 11) { c.FurColor = parts[9]; c.IsPurebred = bool.Parse(parts[10]); }
                            else if (m is Cow cow && parts.Length >= 10) cow.MilkProduction = double.Parse(parts[9]);
                            else if (m is Horse h && parts.Length >= 10) h.IsTrained = bool.Parse(parts[9]);
                        }
                        else if (a is Reptile r && parts.Length >= 9)
                        {
                            r.BodyLength = double.Parse(parts[7]);
                            r.LivesInWater = bool.Parse(parts[8]);
                            if (r is Snake s && parts.Length >= 10) s.Speed = double.Parse(parts[9]);
                            else if (r is Turtle t && parts.Length >= 10) t.ShellWidth = double.Parse(parts[9]);
                            else if (r is Lizard l && parts.Length >= 10) l.CanRegrowTail = bool.Parse(parts[9]);
                        }
                        else if (a is Bird b && parts.Length >= 8)
                        {
                            b.WingSpan = double.Parse(parts[7]);
                            if (b is Falcon f && parts.Length >= 9) f.DiveSpeed = double.Parse(parts[8]);
                            else if (b is Pigeon p && parts.Length >= 9) p.IsHoming = bool.Parse(parts[8]);
                        }
                        else if (a is Insect i && parts.Length >= 8)
                        {
                            i.IsPoisonous = bool.Parse(parts[7]);
                            if (i is Butterfly bf && parts.Length >= 9) bf.WingColor = parts[8];
                            else if (i is Bee bee && parts.Length >= 9) bee.MakesHoney = bool.Parse(parts[8]);
                        }

                        Add(a);
                    }
                }

                // Ensure IDs don't restart at M100 and overwrite loaded animals
                if (Count > 0) SetNewID(null);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to load text file: {ex.Message}", ex);
            }
        }

        /// <summary> Helper method to parse the string back into an Enum and call the correct Factory. </summary>
        private Animal CreateAnimalFromString(string speciesName)
        {
            if (Enum.TryParse(speciesName, out MammalSpecies ms)) return MammalFactory.CreateMammal(ms);
            if (Enum.TryParse(speciesName, out ReptileSpecies rs)) return ReptileFactory.CreateReptile(rs);
            if (Enum.TryParse(speciesName, out BirdSpecies bs)) return BirdFactory.CreateBird(bs);
            if (Enum.TryParse(speciesName, out InsectSpecies ispec)) return InsectFactory.CreateInsect(ispec);
            return null;
        }
    }
}