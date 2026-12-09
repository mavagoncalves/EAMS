using EAMS.Birds.Species;
using System;
using System.Windows.Forms;

namespace EAMS.Birds
{
    /// <summary>
    /// A dialog form for editing Bird-specific data.
    /// Adapts the UI dynamically based on the specific species (Falcon, Pigeon).
    /// </summary>
    public partial class BirdView : Form
    {
        // The object we are editing. It is typed as Bird but holds a specific subclass.
        private Bird bird;

        /// <summary>
        /// Constructor receives the specific object created by the BirdFactory.
        /// </summary>
        public BirdView(Bird birdToEdit)
        {
            InitializeComponent();

            this.bird = birdToEdit;

            InitializeGUI();
        }

        private void InitializeGUI()
        {
            this.Text = "Add specific data for " + bird.GetType().Name;

            // Setup general bird fields
            lblTitle1.Text = "Wingspan (cm):";

            // Setup species-specific fields using Dynamic Binding
            SetupSpeciesFields();
        }

        private void LoadDataToUI()
        {
            // 1. Load Category Data
            if (bird.WingSpan > 0) txtWingSpan.Text = bird.WingSpan.ToString();

            // 2. Load Species Data
            if (bird is Falcon falcon)
            {
                if (falcon.DiveSpeed > 0) txtSpec1.Text = falcon.DiveSpeed.ToString();
            }
            else if (bird is Pigeon pigeon)
            {
                chkSpec.Checked = pigeon.IsHoming;
            }
        }

        /// <summary>
        /// Dynamically shows/hides controls based on the actual type of the bird object.
        /// </summary>
        private void SetupSpeciesFields()
        {
            // Reset optional fields
            lblSpec1.Visible = false; txtSpec1.Visible = false;
            chkSpec.Visible = false;

            if (bird is Falcon)
            {
                lblSpec1.Text = "Dive Speed (km/h):";
                lblSpec1.Visible = true;
                txtSpec1.Visible = true;
            }
            else if (bird is Pigeon)
            {
                chkSpec.Text = "Is Homing";
                chkSpec.Visible = true;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            // 1. Validate and Save Bird-level data (Wingspan)
            if (!SaveBirdData())
            {
                MessageBox.Show("Please enter a valid number for Wingspan.");
                this.DialogResult = DialogResult.None; // Keep dialog open
                return;
            }

            // 2. Validate and Save Species-level data
            SaveSpeciesData();

            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        /// <summary>
        /// Saves data common to all birds.
        /// </summary>
        private bool SaveBirdData()
        {
            (double wingspan, bool ok) = NumericUtility.GetDouble(txtWingSpan.Text);

            if (ok)
            {
                bird.WingSpan = wingspan;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Uses polymorphism to save data specific to the concrete class.
        /// </summary>
        private void SaveSpeciesData()
        {
            if (bird is Falcon falcon)
            {
                (double speed, bool ok) = NumericUtility.GetDouble(txtSpec1.Text);
                if (ok) falcon.DiveSpeed = speed;
            }
            else if (bird is Pigeon pigeon)
            {
                pigeon.IsHoming = chkSpec.Checked;
            }
        }
    }
}
