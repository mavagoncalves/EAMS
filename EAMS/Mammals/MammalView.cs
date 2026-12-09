using EAMS.Mammals.Species;
using System;
using System.Windows.Forms;

namespace EAMS.Mammals
{
    /// <summary>
    /// A dialog form for editing Mammal-specific data.
    /// Adapts the UI dynamically based on the specific species (Dog, Cat, etc.).
    /// </summary>
    public partial class MammalView : Form
    {
        // The object we are editing. note: It is typed as Mammal, but could be a Dog/Cat at runtime.
        private Mammal mammal;

        /// <summary>
        /// Constructor receives the specific object created by the Factory.
        /// </summary>
        public MammalView(Mammal mammalToEdit)
        {
            InitializeComponent();

            this.mammal = mammalToEdit;

            InitializeGUI();
            LoadDataToUI();
        }

        private void InitializeGUI()
        {
            // Set title and basic labels
            this.Text = "Add specific data for " + mammal.GetType().Name;

            // Setup GUI based on the specific species type (Dynamic Binding)
            SetupSpeciesFields();
        }

        /// <summary>
        /// Reads the data from the passed object and populates the textboxes.
        /// This is crucial for the "Change" (Edit) functionality.
        /// </summary>
        private void LoadDataToUI()
        {
            // 1. Load data common to all mammals
            // Assuming default value of 0 means it hasn't been set yet.
            if (mammal.NumOfTeeth > 0) txtTeeth.Text = mammal.NumOfTeeth.ToString();
            if (mammal.TailLength > 0) txtTail.Text = mammal.TailLength.ToString();

            // 2. Load data specific to the exact species
            if (mammal is Dog dog)
            {
                txtSpec1.Text = dog.Breed;
            }
            else if (mammal is Cat cat)
            {
                txtSpec1.Text = cat.FurColor;
                chkSpec.Checked = cat.IsPurebred;
            }
            else if (mammal is Cow cow)
            {
                if (cow.MilkProduction > 0) txtSpec1.Text = cow.MilkProduction.ToString();
            }
            else if (mammal is Horse horse)
            {
                chkSpec.Checked = horse.IsTrained;
            }
        }

        /// <summary>
        /// Dynamically shows/hides controls based on the actual type of the mammal object.
        /// </summary>
        private void SetupSpeciesFields()
        {
            // Hide all optional fields first
            lblSpec1.Visible = false; txtSpec1.Visible = false;
            lblSpec2.Visible = false; txtSpec2.Visible = false;
            chkSpec.Visible = false;

            if (mammal is Dog)
            {
                lblSpec1.Text = "Breed:";
                lblSpec1.Visible = true;
                txtSpec1.Visible = true;
                // Dog doesn't use the checkbox or second text field in this example
            }
            else if (mammal is Cat)
            {
                lblSpec1.Text = "Fur Color:";
                lblSpec1.Visible = true;
                txtSpec1.Visible = true;

                chkSpec.Text = "Is Purebred";
                chkSpec.Visible = true;
            }
            else if (mammal is Cow)
            {
                lblSpec1.Text = "Milk Production (L):";
                lblSpec1.Visible = true;
                txtSpec1.Visible = true;
            }
            else if (mammal is Horse)
            {
                chkSpec.Text = "Is Trained";
                chkSpec.Visible = true;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            // 1. Validate and Save Mammal-level data (Teeth, Tail)
            if (!SaveMammalData())
            {
                MessageBox.Show("Please enter valid numbers for Teeth and Tail Length.");
                this.DialogResult = DialogResult.None; // Prevent closing
                return;
            }

            // 2. Validate and Save Species-level data (Breed, Milk, etc.)
            SaveSpeciesData();

            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        /// <summary>
        /// Saves data common to all mammals.
        /// </summary>
        private bool SaveMammalData()
        {
            (int teeth, bool teethOk) = NumericUtility.GetInteger(txtTeeth.Text);
            (double tail, bool tailOk) = NumericUtility.GetDouble(txtTail.Text);

            if (teethOk && tailOk)
            {
                mammal.NumOfTeeth = teeth;
                mammal.TailLength = tail;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Uses polymorphism to save data specific to the concrete class.
        /// </summary>
        private void SaveSpeciesData()
        {
            if (mammal is Dog dog)
            {
                dog.Breed = txtSpec1.Text;
            }
            else if (mammal is Cat cat)
            {
                cat.FurColor = txtSpec1.Text;
                cat.IsPurebred = chkSpec.Checked;
            }
            else if (mammal is Cow cow)
            {
                (double milk, bool ok) = NumericUtility.GetDouble(txtSpec1.Text);
                if (ok) cow.MilkProduction = milk;
            }
            else if (mammal is Horse horse)
            {
                horse.IsTrained = chkSpec.Checked;
            }
        }
    }
}
