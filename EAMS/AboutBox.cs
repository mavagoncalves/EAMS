using System;
using System.Windows.Forms;

namespace EAMS
{
    /// <summary>
    ///  AboutBox form to display application information.
    ///  </summary>
    public partial class AboutBox : Form
    {
        public AboutBox()
        {
            InitializeComponent();

            // Set labels
            lblAppName.Text = "EAMS - EcoPark Animal Management System";
            lblVersion.Text = "Version 1.0.1";
            lblAuthor.Text = "Developed by: Valentina Goncalves";
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblVersion_Click(object sender, EventArgs e)
        {

        }
    }
}
