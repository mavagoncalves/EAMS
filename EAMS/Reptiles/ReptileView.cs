using EAMS.Reptiles;
using EAMS.Reptiles.Species;
using System;
using System.Windows.Forms;

namespace EAMS
{
    /// <summary>
    /// A dialog form for editing Reptile-specific data.
    /// Adapts the UI dynamically based on the specific species (Snake, Turtle, Lizard).
    /// </summary>
    public partial class ReptileView : Form
    {
        // The object we are editing. It is typed as Reptile but holds a specific subclass.
        private Reptile reptile;

        /// <summary>
        /// Constructor receives the specific object created by the ReptileFactory.
        /// </summary>
        public ReptileView(Reptile reptileToEdit)
        {
            InitializeComponent();

            this.reptile = reptileToEdit;

            InitializeGUI();
            LoadDataToUI();
        }

        private void InitializeGUI()
        {
            this.Text = "Add specific data for " + reptile.GetType().Name;

            // Setup general reptile fields
            lblTitle1.Text = "Body Length:";
            chkCategory.Text = "Lives in Water";
            chkCategory.Visible = true;

            // Setup species-specific fields using Dynamic Binding
            SetupSpeciesFields();
        }

        private void LoadDataToUI()
        {
            // 1. Load Category Data
            if (reptile.BodyLength > 0) txtLength.Text = reptile.BodyLength.ToString();
            chkCategory.Checked = reptile.LivesInWater;

            // 2. Load Species Data
            if (reptile is Snake snake)
            {
                if (snake.Speed > 0) txtSpec1.Text = snake.Speed.ToString();
            }
            else if (reptile is Turtle turtle)
            {
                if (turtle.ShellWidth > 0) txtSpec1.Text = turtle.ShellWidth.ToString();
            }
            else if (reptile is Lizard lizard)
            {
                chkSpec.Checked = lizard.CanRegrowTail;
            }
        }

        /// <summary>
        /// Dynamically shows/hides controls based on the actual type of the reptile object.
        /// </summary>
        private void SetupSpeciesFields()
        {
            // Reset optional fields
            lblSpec1.Visible = false; txtSpec1.Visible = false;
            chkSpec.Visible = false;

            if (reptile is Snake)
            {
                lblSpec1.Text = "Speed:";
                lblSpec1.Visible = true;
                txtSpec1.Visible = true;
            }
            else if (reptile is Turtle)
            {
                lblSpec1.Text = "Shell Width:";
                lblSpec1.Visible = true;
                txtSpec1.Visible = true;
            }
            else if (reptile is Lizard)
            {
                chkSpec.Text = "Can Regrow Tail";
                chkSpec.Visible = true;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            // 1. Validate and Save Reptile-level data
            if (!SaveReptileData())
            {
                MessageBox.Show("Please enter a valid number for Body Length.");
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
        /// Saves data common to all reptiles.
        /// </summary>
        private bool SaveReptileData()
        {
            (double length, bool lengthOk) = NumericUtility.GetDouble(txtLength.Text);

            if (lengthOk)
            {
                reptile.BodyLength = length;
                reptile.LivesInWater = chkCategory.Checked;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Uses polymorphism to save data specific to the concrete class.
        /// </summary>
        private void SaveSpeciesData()
        {
            if (reptile is Snake snake)
            {
                (double speed, bool ok) = NumericUtility.GetDouble(txtSpec1.Text);
                if (ok) snake.Speed = speed;
            }
            else if (reptile is Turtle turtle)
            {
                (double width, bool ok) = NumericUtility.GetDouble(txtSpec1.Text);
                if (ok) turtle.ShellWidth = width;
            }
            else if (reptile is Lizard lizard)
            {
                lizard.CanRegrowTail = chkSpec.Checked;
            }
        }
    }
}