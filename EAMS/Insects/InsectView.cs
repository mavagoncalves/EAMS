using EAMS.Insects.Species;
using System;
using System.Windows.Forms;

namespace EAMS.Insects
{
    /// <summary>
    /// A dialog form for editing Insect-specific data.
    /// Adapts the UI dynamically based on the specific species.
    /// </summary>
    public partial class InsectView : Form
    {
        private Insect insect;

        public InsectView(Insect insectToEdit)
        {
            InitializeComponent();
            this.insect = insectToEdit;
            InitializeGUI();
        }

        private void InitializeGUI()
        {
            this.Text = "Add specific data for " + insect.GetType().Name;

            // Setup general insect fields
            chkCategory.Text = "Is Poisonous";
            chkCategory.Visible = true;

            // Setup species-specific fields using Dynamic Binding
            SetupSpeciesFields();
        }

        private void LoadDataToUI()
        {
            // 1. Load Category Data
            chkCategory.Checked = insect.IsPoisonous;

            // 2. Load Species Data
            if (insect is Butterfly butterfly)
            {
                txtSpec1.Text = butterfly.WingColor;
            }
            else if (insect is Bee bee)
            {
                chkSpec.Checked = bee.MakesHoney;
            }
        }

        private void SetupSpeciesFields()
        {
            // Reset optional fields
            lblSpec1.Visible = false; txtSpec1.Visible = false;
            chkSpec.Visible = false;

            if (insect is Butterfly)
            {
                lblSpec1.Text = "Wing Color:";
                lblSpec1.Visible = true;
                txtSpec1.Visible = true;
            }
            else if (insect is Bee)
            {
                chkSpec.Text = "Makes Honey";
                chkSpec.Visible = true;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            // Save Insect-level data
            insect.IsPoisonous = chkCategory.Checked;

            // Save Species-level data
            if (insect is Butterfly butterfly)
            {
                butterfly.WingColor = txtSpec1.Text;
            }
            else if (insect is Bee bee)
            {
                bee.MakesHoney = chkSpec.Checked;
            }

            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
