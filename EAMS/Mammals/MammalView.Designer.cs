namespace EAMS.Mammals
{
    partial class MammalView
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
            this.grpMammalData = new System.Windows.Forms.GroupBox();
            this.txtTail = new System.Windows.Forms.TextBox();
            this.lblTail = new System.Windows.Forms.Label();
            this.txtTeeth = new System.Windows.Forms.TextBox();
            this.lblTeeth = new System.Windows.Forms.Label();
            this.grpSpeciesData = new System.Windows.Forms.GroupBox();
            this.chkSpec = new System.Windows.Forms.CheckBox();
            this.txtSpec2 = new System.Windows.Forms.TextBox();
            this.lblSpec2 = new System.Windows.Forms.Label();
            this.txtSpec1 = new System.Windows.Forms.TextBox();
            this.lblSpec1 = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpMammalData.SuspendLayout();
            this.grpSpeciesData.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpMammalData
            // 
            this.grpMammalData.Controls.Add(this.txtTail);
            this.grpMammalData.Controls.Add(this.lblTail);
            this.grpMammalData.Controls.Add(this.txtTeeth);
            this.grpMammalData.Controls.Add(this.lblTeeth);
            this.grpMammalData.Location = new System.Drawing.Point(12, 12);
            this.grpMammalData.Name = "grpMammalData";
            this.grpMammalData.Size = new System.Drawing.Size(360, 100);
            this.grpMammalData.TabIndex = 0;
            this.grpMammalData.TabStop = false;
            this.grpMammalData.Text = "General Mammal Data";
            // 
            // txtTail
            // 
            this.txtTail.Location = new System.Drawing.Point(150, 60);
            this.txtTail.Name = "txtTail";
            this.txtTail.Size = new System.Drawing.Size(100, 23);
            this.txtTail.TabIndex = 3;
            // 
            // lblTail
            // 
            this.lblTail.AutoSize = true;
            this.lblTail.Location = new System.Drawing.Point(20, 63);
            this.lblTail.Name = "lblTail";
            this.lblTail.Size = new System.Drawing.Size(94, 15);
            this.lblTail.TabIndex = 2;
            this.lblTail.Text = "Tail Length (cm):";
            // 
            // txtTeeth
            // 
            this.txtTeeth.Location = new System.Drawing.Point(150, 30);
            this.txtTeeth.Name = "txtTeeth";
            this.txtTeeth.Size = new System.Drawing.Size(100, 23);
            this.txtTeeth.TabIndex = 1;
            // 
            // lblTeeth
            // 
            this.lblTeeth.AutoSize = true;
            this.lblTeeth.Location = new System.Drawing.Point(20, 33);
            this.lblTeeth.Name = "lblTeeth";
            this.lblTeeth.Size = new System.Drawing.Size(99, 15);
            this.lblTeeth.TabIndex = 0;
            this.lblTeeth.Text = "Number of Teeth:";
            // 
            // grpSpeciesData
            // 
            this.grpSpeciesData.Controls.Add(this.chkSpec);
            this.grpSpeciesData.Controls.Add(this.txtSpec2);
            this.grpSpeciesData.Controls.Add(this.lblSpec2);
            this.grpSpeciesData.Controls.Add(this.txtSpec1);
            this.grpSpeciesData.Controls.Add(this.lblSpec1);
            this.grpSpeciesData.Location = new System.Drawing.Point(12, 120);
            this.grpSpeciesData.Name = "grpSpeciesData";
            this.grpSpeciesData.Size = new System.Drawing.Size(360, 130);
            this.grpSpeciesData.TabIndex = 1;
            this.grpSpeciesData.TabStop = false;
            this.grpSpeciesData.Text = "Species Specific Data";
            // 
            // chkSpec
            // 
            this.chkSpec.AutoSize = true;
            this.chkSpec.Location = new System.Drawing.Point(150, 95);
            this.chkSpec.Name = "chkSpec";
            this.chkSpec.Size = new System.Drawing.Size(83, 19);
            this.chkSpec.TabIndex = 4;
            this.chkSpec.Text = "checkBox1";
            this.chkSpec.UseVisualStyleBackColor = true;
            // 
            // txtSpec2
            // 
            this.txtSpec2.Location = new System.Drawing.Point(150, 60);
            this.txtSpec2.Name = "txtSpec2";
            this.txtSpec2.Size = new System.Drawing.Size(180, 23);
            this.txtSpec2.TabIndex = 3;
            // 
            // lblSpec2
            // 
            this.lblSpec2.AutoSize = true;
            this.lblSpec2.Location = new System.Drawing.Point(20, 63);
            this.lblSpec2.Name = "lblSpec2";
            this.lblSpec2.Size = new System.Drawing.Size(38, 15);
            this.lblSpec2.TabIndex = 2;
            this.lblSpec2.Text = "label2";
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
            this.btnOK.Location = new System.Drawing.Point(60, 270);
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
            this.btnCancel.Location = new System.Drawing.Point(220, 270);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // MammalView
            // 
            this.AcceptButton = this.btnOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(384, 321);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.grpSpeciesData);
            this.Controls.Add(this.grpMammalData);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MammalView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Mammal Details";
            this.grpMammalData.ResumeLayout(false);
            this.grpMammalData.PerformLayout();
            this.grpSpeciesData.ResumeLayout(false);
            this.grpSpeciesData.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpMammalData;
        private System.Windows.Forms.TextBox txtTail;
        private System.Windows.Forms.Label lblTail;
        private System.Windows.Forms.TextBox txtTeeth;
        private System.Windows.Forms.Label lblTeeth;
        private System.Windows.Forms.GroupBox grpSpeciesData;
        private System.Windows.Forms.CheckBox chkSpec;
        private System.Windows.Forms.TextBox txtSpec2;
        private System.Windows.Forms.Label lblSpec2;
        private System.Windows.Forms.TextBox txtSpec1;
        private System.Windows.Forms.Label lblSpec1;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}