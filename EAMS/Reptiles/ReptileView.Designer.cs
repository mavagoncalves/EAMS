namespace EAMS
{
    partial class ReptileView
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpReptileData = new System.Windows.Forms.GroupBox();
            this.chkCategory = new System.Windows.Forms.CheckBox();
            this.txtLength = new System.Windows.Forms.TextBox();
            this.lblTitle1 = new System.Windows.Forms.Label();
            this.grpSpeciesData = new System.Windows.Forms.GroupBox();
            this.chkSpec = new System.Windows.Forms.CheckBox();
            this.txtSpec1 = new System.Windows.Forms.TextBox();
            this.lblSpec1 = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpReptileData.SuspendLayout();
            this.grpSpeciesData.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpReptileData
            // 
            this.grpReptileData.Controls.Add(this.chkCategory);
            this.grpReptileData.Controls.Add(this.txtLength);
            this.grpReptileData.Controls.Add(this.lblTitle1);
            this.grpReptileData.Location = new System.Drawing.Point(12, 12);
            this.grpReptileData.Name = "grpReptileData";
            this.grpReptileData.Size = new System.Drawing.Size(360, 100);
            this.grpReptileData.TabIndex = 0;
            this.grpReptileData.TabStop = false;
            this.grpReptileData.Text = "General Reptile Data";
            // 
            // chkCategory
            // 
            this.chkCategory.AutoSize = true;
            this.chkCategory.Location = new System.Drawing.Point(150, 60);
            this.chkCategory.Name = "chkCategory";
            this.chkCategory.Size = new System.Drawing.Size(100, 19);
            this.chkCategory.TabIndex = 2;
            this.chkCategory.Text = "Lives in Water";
            this.chkCategory.UseVisualStyleBackColor = true;
            // 
            // txtLength
            // 
            this.txtLength.Location = new System.Drawing.Point(150, 30);
            this.txtLength.Name = "txtLength";
            this.txtLength.Size = new System.Drawing.Size(100, 23);
            this.txtLength.TabIndex = 1;
            // 
            // lblTitle1
            // 
            this.lblTitle1.AutoSize = true;
            this.lblTitle1.Location = new System.Drawing.Point(20, 33);
            this.lblTitle1.Name = "lblTitle1";
            this.lblTitle1.Size = new System.Drawing.Size(77, 15);
            this.lblTitle1.TabIndex = 0;
            this.lblTitle1.Text = "Body Length:";
            // 
            // grpSpeciesData
            // 
            this.grpSpeciesData.Controls.Add(this.chkSpec);
            this.grpSpeciesData.Controls.Add(this.txtSpec1);
            this.grpSpeciesData.Controls.Add(this.lblSpec1);
            this.grpSpeciesData.Location = new System.Drawing.Point(12, 120);
            this.grpSpeciesData.Name = "grpSpeciesData";
            this.grpSpeciesData.Size = new System.Drawing.Size(360, 100);
            this.grpSpeciesData.TabIndex = 1;
            this.grpSpeciesData.TabStop = false;
            this.grpSpeciesData.Text = "Species Specific Data";
            // 
            // chkSpec
            // 
            this.chkSpec.AutoSize = true;
            this.chkSpec.Location = new System.Drawing.Point(150, 60);
            this.chkSpec.Name = "chkSpec";
            this.chkSpec.Size = new System.Drawing.Size(83, 19);
            this.chkSpec.TabIndex = 4;
            this.chkSpec.Text = "checkBox1";
            this.chkSpec.UseVisualStyleBackColor = true;
            // 
            // txtSpec1
            // 
            this.txtSpec1.Location = new System.Drawing.Point(150, 30);
            this.txtSpec1.Name = "txtSpec1";
            this.txtSpec1.Size = new System.Drawing.Size(180, 23);
            this.txtSpec1.TabIndex = 1;
            // 
            // lblSpec1
            // 
            this.lblSpec1.AutoSize = true;
            this.lblSpec1.Location = new System.Drawing.Point(20, 33);
            this.lblSpec1.Name = "lblSpec1";
            this.lblSpec1.Size = new System.Drawing.Size(38, 15);
            this.lblSpec1.TabIndex = 0;
            this.lblSpec1.Text = "label1";
            // 
            // btnOK
            // 
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Location = new System.Drawing.Point(60, 240);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(100, 30);
            this.btnOK.TabIndex = 2;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(220, 240);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // ReptileView
            // 
            this.AcceptButton = this.btnOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(384, 291);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.grpSpeciesData);
            this.Controls.Add(this.grpReptileData);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ReptileView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Reptile Details";
            this.grpReptileData.ResumeLayout(false);
            this.grpReptileData.PerformLayout();
            this.grpSpeciesData.ResumeLayout(false);
            this.grpSpeciesData.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpReptileData;
        private System.Windows.Forms.TextBox txtLength;
        private System.Windows.Forms.Label lblTitle1;
        private System.Windows.Forms.CheckBox chkCategory;
        private System.Windows.Forms.GroupBox grpSpeciesData;
        private System.Windows.Forms.CheckBox chkSpec;
        private System.Windows.Forms.TextBox txtSpec1;
        private System.Windows.Forms.Label lblSpec1;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}