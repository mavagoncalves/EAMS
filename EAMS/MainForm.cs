using EAMS.AnimalsGen;
using EAMS.Birds;
using EAMS.Insects;
using EAMS.Mammals;
using EAMS.Reptiles;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace EAMS
{
    /// <summary>
    /// The main window of the application.
    /// Handles the core workflow: Category selection -> Object Creation -> Data Entry -> Display.
    /// </summary>
    public partial class MainForm : Form
    {
        // The manager that holds ALL animals
        private AnimalManager animalManager = new AnimalManager();
        // Polymorphic variable: Holds any specific animal (Dog, Snake, Falcon) as a generic Animal.
        private Animal currAnimal;
        private string currentFileName = string.Empty;
        private bool isJsonFormat = true;

        public MainForm()
        {
            InitializeComponent();

            // Setup the initial state of the GUI
            InitializeGUI();

            this.AutoSize = true;
            //this.Size = new System.Drawing.Size(885, 665);
            this.MinimumSize = new System.Drawing.Size(885, 665);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        /// <summary>
        /// Resets the GUI to a clean state and populates the static combo boxes.
        /// </summary>
        private void InitializeGUI()
        {
            // Clear input controls
            txtName.Text = string.Empty;
            txtAge.Text = string.Empty;
            txtWeight.Text = string.Empty;
            txtAnimalInfo.Text = string.Empty;
            if (pbxAnimal.Image != null) pbxAnimal.Image = null;

            // Populate Gender ComboBox from Enum
            cmbGender.DataSource = Enum.GetValues(typeof(GenderType));
            cmbGender.SelectedIndex = (int)GenderType.Unknown;

            // Populate Category ListBox from Enum
            lstCategories.DataSource = Enum.GetValues(typeof(CategoryType));
            lstCategories.SelectedIndex = -1; // Deselect initially
            lstSpecies.DataSource = null;     // Clear species list
        }

        /// <summary>
        /// Triggered when the user selects a Category.
        /// Dynamically updates the Species listbox to show only relevant animals.
        /// </summary>
        private void lstCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstCategories.SelectedIndex == -1) return;

            CategoryType selectedCategory = (CategoryType)lstCategories.SelectedItem;
            lstSpecies.DataSource = null;

            // Load the correct Enum based on the Category selection
            switch (selectedCategory)
            {
                case CategoryType.Mammal:
                    lstSpecies.DataSource = Enum.GetValues(typeof(MammalSpecies));
                    break;

                case CategoryType.Reptile:
                    lstSpecies.DataSource = Enum.GetValues(typeof(ReptileSpecies));
                    break;

                case CategoryType.Bird:
                    lstSpecies.DataSource = Enum.GetValues(typeof(BirdSpecies));
                    break;

                case CategoryType.Insect:
                    lstSpecies.DataSource = Enum.GetValues(typeof(InsectSpecies));
                    break;
            }
        }

        /// <summary>
        /// The main action method. Orchestrates validation, object creation, and display.
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Ensure a Category and Species are selected
            if (lstCategories.SelectedIndex == -1 || lstSpecies.SelectedIndex == -1)
            {
                MessageBox.Show("Please select both a Category and a Species.");
                return;
            }

            // Ensure General Data is valid
            if (!CheckGeneralInput())
            {
                MessageBox.Show("Please enter valid Name, Age, and Weight.");
                return;
            }

            // Delegate to helper method to handle Factories and Views
            CreateAnimalObject();

            // If animal is null, the user cancelled the operation
            if (currAnimal == null) return;

            // Add the general data from MainForm to the specific object
            SetGeneralData();

            // Generate ID and add to Manager (Grade C/B/A requirement)
            animalManager.SetNewID(currAnimal);
            animalManager.Add(currAnimal);

            currAnimal = null; // Reset temp variable

            UpdateRegisteredAnimalsList();
            InitializeGUI(); // Clear inputs for the next entry
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int index = lstRegisteredAnimals.SelectedIndex;
            if (index != -1)
            {
                animalManager.DeleteAt(index);
                UpdateRegisteredAnimalsList();
                txtAnimalInfo.Text = string.Empty;
                pbxAnimal.Image = null;
            }
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            int index = lstRegisteredAnimals.SelectedIndex;
            if (index == -1)
            {
                MessageBox.Show("Please select an animal from the list to change.");
                return;
            }

            // 1. Get the animal we want to edit
            Animal animalToEdit = animalManager.GetAt(index);

            // 2. Make sure the textboxes have valid data
            if (!CheckGeneralInput())
            {
                MessageBox.Show("Please ensure Name, Age, and Weight are valid before saving.");
                return;
            }

            // 3. Save the new basic data from the textboxes into the animal object
            animalToEdit.Name = txtName.Text;
            animalToEdit.Gender = (GenderType)cmbGender.SelectedItem;

            (int age, bool ageSuccess) = NumericUtility.GetInteger(txtAge.Text);
            if (ageSuccess) animalToEdit.Age = age;

            (double weight, bool weightSuccess) = NumericUtility.GetDouble(txtWeight.Text);
            if (weightSuccess) animalToEdit.Weight = weight;

            // 4. Open the specific window (like MammalView) to edit special properties
            bool userClickedOK = false;

            if (animalToEdit is Mammal myMammal)
            {
                MammalView view = new MammalView(myMammal);
                userClickedOK = (view.ShowDialog() == DialogResult.OK);
            }
            else if (animalToEdit is Reptile myReptile)
            {
                ReptileView view = new ReptileView(myReptile);
                userClickedOK = (view.ShowDialog() == DialogResult.OK);
            }
            else if (animalToEdit is Bird myBird)
            {
                BirdView view = new BirdView(myBird);
                userClickedOK = (view.ShowDialog() == DialogResult.OK);
            }
            else if (animalToEdit is Insect myInsect)
            {
                InsectView view = new InsectView(myInsect);
                userClickedOK = (view.ShowDialog() == DialogResult.OK);
            }

            // 5. If they clicked OK, update the list to show the new changes!
            if (userClickedOK)
            {
                animalManager.ChangeAt(animalToEdit, index);
                UpdateRegisteredAnimalsList();

                // Keep it selected in the list
                lstRegisteredAnimals.SelectedIndex = index;

                MessageBox.Show("Animal updated successfully!");
            }
        }

        /// <summary>
        /// Handles the complex logic of creating specific objects.
        /// Uses Factories to get the object, then opens the specific View to edit it.
        /// </summary>
        private void CreateAnimalObject()
        {
            CategoryType category = (CategoryType)lstCategories.SelectedItem;

            // Get the selected species as a string
            string speciesSelection = lstSpecies.SelectedItem.ToString();

            switch (category)
            {
                case CategoryType.Mammal:
                    // Parse string back to Enum
                    MammalSpecies mammalSpecies = (MammalSpecies)Enum.Parse(typeof(MammalSpecies), speciesSelection);

                    Mammal myMammal = MammalFactory.CreateMammal(mammalSpecies);
                    MammalView mammalView = new MammalView(myMammal);
                    if (mammalView.ShowDialog() == DialogResult.OK) currAnimal = myMammal; else currAnimal = null;
                    break;

                case CategoryType.Reptile:
                    ReptileSpecies reptileSpecies = (ReptileSpecies)Enum.Parse(typeof(ReptileSpecies), speciesSelection);

                    Reptile myReptile = ReptileFactory.CreateReptile(reptileSpecies);
                    ReptileView reptileView = new ReptileView(myReptile);
                    if (reptileView.ShowDialog() == DialogResult.OK) currAnimal = myReptile; else currAnimal = null;
                    break;

                case CategoryType.Bird:
                    BirdSpecies birdSpecies = (BirdSpecies)Enum.Parse(typeof(BirdSpecies), speciesSelection);

                    Bird myBird = BirdFactory.CreateBird(birdSpecies);
                    BirdView birdView = new BirdView(myBird);
                    if (birdView.ShowDialog() == DialogResult.OK) currAnimal = myBird; else currAnimal = null;
                    break;

                case CategoryType.Insect:
                    InsectSpecies insectSpecies = (InsectSpecies)Enum.Parse(typeof(InsectSpecies), speciesSelection);

                    Insect myInsect = InsectFactory.CreateInsect(insectSpecies);
                    InsectView insectView = new InsectView(myInsect);
                    if (insectView.ShowDialog() == DialogResult.OK) currAnimal = myInsect; else currAnimal = null;
                    break;
            }
        }

        /// <summary>
        /// Transfers data from the GUI textboxes to the animal object.
        /// </summary>
        private void SetGeneralData()
        {
            if (currAnimal == null) return;

            currAnimal.Name = txtName.Text;
            currAnimal.Gender = (GenderType)cmbGender.SelectedItem;

            // Safe conversion using NumericUtility
            (int age, bool ageSuccess) = NumericUtility.GetInteger(txtAge.Text);
            if (ageSuccess) currAnimal.Age = age;

            (double weight, bool weightSuccess) = NumericUtility.GetDouble(txtWeight.Text);
            if (weightSuccess) currAnimal.Weight = weight;

            currAnimal.SetSleepTime();
        }

        /// <summary>
        /// Validates that the user has entered text in the required fields.
        /// </summary>
        private bool CheckGeneralInput()
        {
            bool nameOk = !string.IsNullOrEmpty(txtName.Text);
            (int _, bool ageOk) = NumericUtility.GetInteger(txtAge.Text);
            (double _, bool weightOk) = NumericUtility.GetDouble(txtWeight.Text);

            return nameOk && ageOk && weightOk;
        }

        /// <summary>
        /// Handles the "List All Animals" checkbox.
        /// </summary>
        private void chkListAll_CheckedChanged(object sender, EventArgs e)
        {
            // Toggle whether the user can click the category list
            lstCategories.Enabled = !chkListAll.Checked;

            // Clear the current species list
            lstSpecies.DataSource = null;
            lstSpecies.Items.Clear();

            if (chkListAll.Checked)
            {
                // 1. Populate the list with ALL enums
                lstSpecies.Items.AddRange(Enum.GetNames(typeof(MammalSpecies)));
                lstSpecies.Items.AddRange(Enum.GetNames(typeof(ReptileSpecies)));
                lstSpecies.Items.AddRange(Enum.GetNames(typeof(BirdSpecies)));
                lstSpecies.Items.AddRange(Enum.GetNames(typeof(InsectSpecies)));
            }
            else
            {
                // 2. Restore default behavior
                lstCategories.SelectedIndex = -1; // Reset selection
            }
        }

        /// <summary>
        /// When an item is selected in the list, we need to ensure the correct 
        /// Category is selected behind the scenes so the Factory knows what to do.
        /// </summary>
        private void lstSpecies_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstSpecies.SelectedIndex == -1) return;

            // Only do this auto-detection if "List All" is checked
            if (chkListAll.Checked)
            {
                string selectedName = lstSpecies.SelectedItem.ToString();

                // Check if this string exists in the Mammal enum
                if (Enum.IsDefined(typeof(MammalSpecies), selectedName))
                {
                    lstCategories.SelectedItem = CategoryType.Mammal;
                }
                // Check Reptiles
                else if (Enum.IsDefined(typeof(ReptileSpecies), selectedName))
                {
                    lstCategories.SelectedItem = CategoryType.Reptile;
                }
                // Check Birds
                else if (Enum.IsDefined(typeof(BirdSpecies), selectedName))
                {
                    lstCategories.SelectedItem = CategoryType.Bird;
                }
                // Check Insects
                else if (Enum.IsDefined(typeof(InsectSpecies), selectedName))
                {
                    lstCategories.SelectedItem = CategoryType.Insect;
                }
            }
        }

        /// <summary>
        /// Updates the output label by calling the polymorphic ToString method.
        /// </summary>
        private void UpdateRegisteredAnimalsList()
        {
            lstRegisteredAnimals.Items.Clear();
            lstRegisteredAnimals.Items.AddRange(animalManager.ToStringSummaryAllAnimals());
        }

        /// <summary>
        /// Triggered when the user clicks an animal in the list.
        /// Displays all Grade A, B, and C extended details.
        /// </summary>
        private void lstRegisteredAnimals_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = lstRegisteredAnimals.SelectedIndex;
            if (index == -1) return;

            Animal selectedAnimal = animalManager.GetAt(index);

            txtName.Text = selectedAnimal.Name;
            txtAge.Text = selectedAnimal.Age.ToString();
            txtWeight.Text = selectedAnimal.Weight.ToString();
            cmbGender.SelectedItem = selectedAnimal.Gender;

            // Note: you cannot change an existing animal's species.

            // Show the extended info on the right
            DisplayAnimalDetails(selectedAnimal);
        }

        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            // Get the currently selected animal in the listbox
            int index = lstRegisteredAnimals.SelectedIndex;
            if (index == -1)
            {
                MessageBox.Show("Please select an animal first.");
                return;
            }

            Animal selectedAnimal = animalManager.GetAt(index);

            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "Open Image";
                // Filter to show only image files
                dlg.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    // Save the path to the animal object
                    selectedAnimal.ImagePath = dlg.FileName;

                    // Display the image immediately
                    DisplayAnimalDetails(selectedAnimal);
                }
            }
        }

        // Helper method to display the image safely
        private void DisplayAnimalDetails(Animal animal)
        {
            if (animal == null) return;

            // Basic Info
            string details = animal.ToString() + "\n\n";

            // Lifespan
            details += $"Average Lifespan: {animal.GetAverageLifeSpan()} years\n\n";

            // Daily Food
            details += "Daily Food Requirements:\n";
            foreach (var meal in animal.DailyFoodRequirement())
            {
                details += $"- {meal.Key}: {meal.Value}\n";
            }
            details += "\n";

            // Upcoming Events
            details += "Upcoming Events:\n";
            foreach (string ev in animal.GetUpcomingEvents())
            {
                details += $"- {ev}\n";
            }

            txtAnimalInfo.Text = details.Replace("\n", Environment.NewLine);

            // Show Image
            if (!string.IsNullOrEmpty(animal.ImagePath))
            {
                try { pbxAnimal.Image = Image.FromFile(animal.ImagePath); }
                catch { pbxAnimal.Image = null; }
            }
            else
            {
                pbxAnimal.Image = null;
            }
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
           // Sorting
            var sortedAnimals = animalManager.SortAnimalsByNameAndAge();

            string output = "--- SORTED ANIMALS (By Name, then Age) ---\n\n";
            if (sortedAnimals.Count == 0) output += "No animals to sort.";

            foreach (var a in sortedAnimals)
            {
                output += a.ToStringSummary() + "\n";
            }

            txtAnimalInfo.Text = output.Replace("\n", Environment.NewLine);
        }

        private void btnAverageAge_Click(object sender, EventArgs e)
        {
            //  Aggregation / Stats
            double avg = animalManager.GetAverageAge();
            MessageBox.Show($"The average age of all registered animals is:\n\n{avg:F1} years.", "Average Age", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            //nFiltering 
            if (int.TryParse(txtMinAge.Text, out int min) && int.TryParse(txtMaxAge.Text, out int max))
            {
                var filteredAnimals = animalManager.FilterByAgeRange(min, max);

                string output = $"--- FILTERED ANIMALS ({min} to {max} years old) ---\n\n";
                if (filteredAnimals.Count == 0) output += "No animals found in this age range.";

                foreach (var a in filteredAnimals)
                {
                    output += a.ToStringSummary() + "\n";
                }

                txtAnimalInfo.Text = output.Replace("\n", Environment.NewLine);
            }
            else
            {
                MessageBox.Show("Please enter valid whole numbers for Min and Max Age.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // Searching 
            string searchId = txtSearchId.Text.Trim();

            if (string.IsNullOrEmpty(searchId))
            {
                MessageBox.Show("Please enter an ID to search for (e.g., M100).", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var foundAnimal = animalManager.SearchById(searchId);

            if (foundAnimal != null)
            {
                // We can reuse your awesome detail display method!
                DisplayAnimalDetails(foundAnimal);
            }
            else
            {
                MessageBox.Show($"No animal found with ID: {searchId}", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtAnimalInfo.Text = string.Empty;
                pbxAnimal.Image = null;
            }
        }

        private void mnuFileExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void mnuHelpAbout_Click(object sender, EventArgs e)
        {
            AboutBox aboutBox = new AboutBox();
            aboutBox.ShowDialog();
        }

        private void mnuFileNew_Click(object sender, EventArgs e)
        {
            // Check if they want to discard current data
            DialogResult result = MessageBox.Show("Are you sure you want to start a new session? Unsaved data will be lost.", "Confirm New", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                animalManager.DeleteAll();
                currentFileName = string.Empty;
                UpdateRegisteredAnimalsList();
                InitializeGUI();
            }
        }

        private void mnuFileOpen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "JSON files (*.json)|*.json|Text files (*.txt)|*.txt";
                dlg.Title = "Open Animal Data";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        currentFileName = dlg.FileName;
                        isJsonFormat = currentFileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase);

                        if (isJsonFormat)
                        {
                            animalManager.JsonDeserialize(currentFileName);
                        }
                        else
                        {
                            animalManager.LoadFromText(currentFileName);
                        }

                        UpdateRegisteredAnimalsList();
                        MessageBox.Show("Data loaded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading file:\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void mnuFileSaveAs_Click(object sender, EventArgs e)
        {
            //Check for duplicates before allowing save
            try
            {
                animalManager.ValidateBeforeSave();
            }
            catch (DuplicateAnimalException ex)
            {
                // Caught the custom exception
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Stop the save process
            }

            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "JSON files (*.json)|*.json|Text files (*.txt)|*.txt|XML files (*.xml)|*.xml";
                dlg.Title = "Save Animal Data As";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    currentFileName = dlg.FileName;
                    isJsonFormat = currentFileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase);
                    PerformSave();
                }
            }
        }

        private void mnuFileSave_Click(object sender, EventArgs e)
        {
            // If no file has been selected yet, automatically trigger Save As
            if (string.IsNullOrEmpty(currentFileName))
            {
                mnuFileSaveAs_Click(sender, e);
            }
            else
            {
                try
                {
                    animalManager.ValidateBeforeSave();
                    PerformSave();
                }
                catch (DuplicateAnimalException ex)
                {
                    MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        /// <summary>
        /// Helper method to execute the actual saving logic based on file extension.
        /// </summary>
        private void PerformSave()
        {
            try
            {
                bool success = false;

                if (currentFileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
                    success = animalManager.JsonSerialize(currentFileName);
                else if (currentFileName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                    success = animalManager.XMLSerialize(currentFileName);
                else
                    success = animalManager.SaveAsText(currentFileName); // Save basic text

                if (success)
                    MessageBox.Show("Data saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving file:\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}
