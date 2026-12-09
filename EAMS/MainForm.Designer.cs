namespace EAMS
{
    partial class MainForm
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHelpAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.grpNewAnimal = new System.Windows.Forms.GroupBox();
            this.chkListAll = new System.Windows.Forms.CheckBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lstSpecies = new System.Windows.Forms.ListBox();
            this.lblSpecies = new System.Windows.Forms.Label();
            this.lstCategories = new System.Windows.Forms.ListBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbGender = new System.Windows.Forms.ComboBox();
            this.lblGender = new System.Windows.Forms.Label();
            this.txtWeight = new System.Windows.Forms.TextBox();
            this.lblWeight = new System.Windows.Forms.Label();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.lblAge = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lstRegisteredAnimals = new System.Windows.Forms.ListBox();
            this.btnChange = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.grpAnimalInfo = new System.Windows.Forms.GroupBox();
            this.txtAnimalInfo = new System.Windows.Forms.TextBox();
            this.pbxAnimal = new System.Windows.Forms.PictureBox();
            this.btnLoadImage = new System.Windows.Forms.Button();
            this.grpLINQ = new System.Windows.Forms.GroupBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearchId = new System.Windows.Forms.TextBox();
            this.lblSearchId = new System.Windows.Forms.Label();
            this.btnFilter = new System.Windows.Forms.Button();
            this.txtMaxAge = new System.Windows.Forms.TextBox();
            this.lblMaxAge = new System.Windows.Forms.Label();
            this.txtMinAge = new System.Windows.Forms.TextBox();
            this.lblMinAge = new System.Windows.Forms.Label();
            this.btnAverageAge = new System.Windows.Forms.Button();
            this.btnSort = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.grpNewAnimal.SuspendLayout();
            this.grpAnimalInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxAnimal)).BeginInit();
            this.grpLINQ.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFile,
            this.mnuHelp});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(8, 3, 0, 3);
            this.menuStrip1.Size = new System.Drawing.Size(1266, 35);
            this.menuStrip1.TabIndex = 100;
            // 
            // mnuFile
            // 
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newToolStripMenuItem,
            this.openToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.saveAsToolStripMenuItem,
            this.mnuFileExit});
            this.mnuFile.Name = "mnuFile";
            this.mnuFile.Size = new System.Drawing.Size(54, 29);
            this.mnuFile.Text = "File";
            // 
            // newToolStripMenuItem
            // 
            this.newToolStripMenuItem.Name = "newToolStripMenuItem";
            this.newToolStripMenuItem.Size = new System.Drawing.Size(176, 34);
            this.newToolStripMenuItem.Text = "New";
            this.newToolStripMenuItem.Click += new System.EventHandler(this.mnuFileNew_Click);
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(176, 34);
            this.openToolStripMenuItem.Text = "Open";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.mnuFileOpen_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(176, 34);
            this.saveToolStripMenuItem.Text = "Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.mnuFileSave_Click);
            // 
            // saveAsToolStripMenuItem
            // 
            this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            this.saveAsToolStripMenuItem.Size = new System.Drawing.Size(176, 34);
            this.saveAsToolStripMenuItem.Text = "Save As";
            this.saveAsToolStripMenuItem.Click += new System.EventHandler(this.mnuFileSaveAs_Click);
            // 
            // mnuFileExit
            // 
            this.mnuFileExit.Name = "mnuFileExit";
            this.mnuFileExit.Size = new System.Drawing.Size(176, 34);
            this.mnuFileExit.Text = "Exit";
            this.mnuFileExit.Click += new System.EventHandler(this.mnuFileExit_Click);
            // 
            // mnuHelp
            // 
            this.mnuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHelpAbout});
            this.mnuHelp.Name = "mnuHelp";
            this.mnuHelp.Size = new System.Drawing.Size(65, 29);
            this.mnuHelp.Text = "Help";
            // 
            // mnuHelpAbout
            // 
            this.mnuHelpAbout.Name = "mnuHelpAbout";
            this.mnuHelpAbout.Size = new System.Drawing.Size(164, 34);
            this.mnuHelpAbout.Text = "About";
            this.mnuHelpAbout.Click += new System.EventHandler(this.mnuHelpAbout_Click);
            // 
            // grpNewAnimal
            // 
            this.grpNewAnimal.Controls.Add(this.chkListAll);
            this.grpNewAnimal.Controls.Add(this.btnAdd);
            this.grpNewAnimal.Controls.Add(this.lstSpecies);
            this.grpNewAnimal.Controls.Add(this.btnLoadImage);
            this.grpNewAnimal.Controls.Add(this.lblSpecies);
            this.grpNewAnimal.Controls.Add(this.pbxAnimal);
            this.grpNewAnimal.Controls.Add(this.lstCategories);
            this.grpNewAnimal.Controls.Add(this.lblCategory);
            this.grpNewAnimal.Controls.Add(this.cmbGender);
            this.grpNewAnimal.Controls.Add(this.lblGender);
            this.grpNewAnimal.Controls.Add(this.txtWeight);
            this.grpNewAnimal.Controls.Add(this.lblWeight);
            this.grpNewAnimal.Controls.Add(this.txtAge);
            this.grpNewAnimal.Controls.Add(this.lblAge);
            this.grpNewAnimal.Controls.Add(this.txtName);
            this.grpNewAnimal.Controls.Add(this.lblName);
            this.grpNewAnimal.Location = new System.Drawing.Point(15, 40);
            this.grpNewAnimal.Margin = new System.Windows.Forms.Padding(4);
            this.grpNewAnimal.Name = "grpNewAnimal";
            this.grpNewAnimal.Padding = new System.Windows.Forms.Padding(4);
            this.grpNewAnimal.Size = new System.Drawing.Size(1234, 440);
            this.grpNewAnimal.TabIndex = 0;
            this.grpNewAnimal.TabStop = false;
            this.grpNewAnimal.Text = "Register New Animal";
            // 
            // chkListAll
            // 
            this.chkListAll.AutoSize = true;
            this.chkListAll.Location = new System.Drawing.Point(1004, 293);
            this.chkListAll.Margin = new System.Windows.Forms.Padding(4);
            this.chkListAll.Name = "chkListAll";
            this.chkListAll.Size = new System.Drawing.Size(187, 24);
            this.chkListAll.TabIndex = 13;
            this.chkListAll.Text = "List all animal species";
            this.chkListAll.CheckedChanged += new System.EventHandler(this.chkListAll_CheckedChanged);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(785, 346);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(411, 53);
            this.btnAdd.TabIndex = 12;
            this.btnAdd.Text = "Add Animal";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lstSpecies
            // 
            this.lstSpecies.FormattingEnabled = true;
            this.lstSpecies.ItemHeight = 20;
            this.lstSpecies.Location = new System.Drawing.Point(1004, 53);
            this.lstSpecies.Margin = new System.Windows.Forms.Padding(4);
            this.lstSpecies.Name = "lstSpecies";
            this.lstSpecies.Size = new System.Drawing.Size(192, 224);
            this.lstSpecies.TabIndex = 11;
            this.lstSpecies.SelectedIndexChanged += new System.EventHandler(this.lstSpecies_SelectedIndexChanged);
            // 
            // lblSpecies
            // 
            this.lblSpecies.AutoSize = true;
            this.lblSpecies.Location = new System.Drawing.Point(1004, 26);
            this.lblSpecies.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSpecies.Name = "lblSpecies";
            this.lblSpecies.Size = new System.Drawing.Size(70, 20);
            this.lblSpecies.TabIndex = 10;
            this.lblSpecies.Text = "Species:";
            // 
            // lstCategories
            // 
            this.lstCategories.FormattingEnabled = true;
            this.lstCategories.ItemHeight = 20;
            this.lstCategories.Location = new System.Drawing.Point(785, 53);
            this.lstCategories.Margin = new System.Windows.Forms.Padding(4);
            this.lstCategories.Name = "lstCategories";
            this.lstCategories.Size = new System.Drawing.Size(192, 224);
            this.lstCategories.TabIndex = 9;
            this.lstCategories.SelectedIndexChanged += new System.EventHandler(this.lstCategories_SelectedIndexChanged);
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(785, 26);
            this.lblCategory.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(77, 20);
            this.lblCategory.TabIndex = 14;
            this.lblCategory.Text = "Category:";
            // 
            // cmbGender
            // 
            this.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGender.Location = new System.Drawing.Point(121, 209);
            this.cmbGender.Margin = new System.Windows.Forms.Padding(4);
            this.cmbGender.Name = "cmbGender";
            this.cmbGender.Size = new System.Drawing.Size(256, 28);
            this.cmbGender.TabIndex = 15;
            // 
            // lblGender
            // 
            this.lblGender.AutoSize = true;
            this.lblGender.Location = new System.Drawing.Point(18, 213);
            this.lblGender.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(67, 20);
            this.lblGender.TabIndex = 16;
            this.lblGender.Text = "Gender:";
            // 
            // txtWeight
            // 
            this.txtWeight.Location = new System.Drawing.Point(121, 156);
            this.txtWeight.Margin = new System.Windows.Forms.Padding(4);
            this.txtWeight.Name = "txtWeight";
            this.txtWeight.Size = new System.Drawing.Size(127, 26);
            this.txtWeight.TabIndex = 17;
            // 
            // lblWeight
            // 
            this.lblWeight.AutoSize = true;
            this.lblWeight.Location = new System.Drawing.Point(18, 160);
            this.lblWeight.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWeight.Name = "lblWeight";
            this.lblWeight.Size = new System.Drawing.Size(63, 20);
            this.lblWeight.TabIndex = 18;
            this.lblWeight.Text = "Weight:";
            // 
            // txtAge
            // 
            this.txtAge.Location = new System.Drawing.Point(121, 102);
            this.txtAge.Margin = new System.Windows.Forms.Padding(4);
            this.txtAge.Name = "txtAge";
            this.txtAge.Size = new System.Drawing.Size(127, 26);
            this.txtAge.TabIndex = 19;
            // 
            // lblAge
            // 
            this.lblAge.AutoSize = true;
            this.lblAge.Location = new System.Drawing.Point(18, 106);
            this.lblAge.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(42, 20);
            this.lblAge.TabIndex = 20;
            this.lblAge.Text = "Age:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(121, 49);
            this.txtName.Margin = new System.Windows.Forms.Padding(4);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(256, 26);
            this.txtName.TabIndex = 21;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(18, 53);
            this.lblName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(55, 20);
            this.lblName.TabIndex = 22;
            this.lblName.Text = "Name:";
            // 
            // lstRegisteredAnimals
            // 
            this.lstRegisteredAnimals.Font = new System.Drawing.Font("Consolas", 9F);
            this.lstRegisteredAnimals.FormattingEnabled = true;
            this.lstRegisteredAnimals.ItemHeight = 22;
            this.lstRegisteredAnimals.Location = new System.Drawing.Point(15, 507);
            this.lstRegisteredAnimals.Margin = new System.Windows.Forms.Padding(4);
            this.lstRegisteredAnimals.Name = "lstRegisteredAnimals";
            this.lstRegisteredAnimals.Size = new System.Drawing.Size(616, 356);
            this.lstRegisteredAnimals.TabIndex = 14;
            this.lstRegisteredAnimals.SelectedIndexChanged += new System.EventHandler(this.lstRegisteredAnimals_SelectedIndexChanged);
            // 
            // btnChange
            // 
            this.btnChange.Location = new System.Drawing.Point(17, 880);
            this.btnChange.Margin = new System.Windows.Forms.Padding(4);
            this.btnChange.Name = "btnChange";
            this.btnChange.Size = new System.Drawing.Size(154, 40);
            this.btnChange.TabIndex = 15;
            this.btnChange.Text = "Change";
            this.btnChange.Click += new System.EventHandler(this.btnChange_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(200, 880);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(154, 40);
            this.btnDelete.TabIndex = 16;
            this.btnDelete.Text = "Delete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // grpAnimalInfo
            // 
            this.grpAnimalInfo.Controls.Add(this.txtAnimalInfo);
            this.grpAnimalInfo.Location = new System.Drawing.Point(656, 507);
            this.grpAnimalInfo.Margin = new System.Windows.Forms.Padding(4);
            this.grpAnimalInfo.Name = "grpAnimalInfo";
            this.grpAnimalInfo.Padding = new System.Windows.Forms.Padding(4);
            this.grpAnimalInfo.Size = new System.Drawing.Size(591, 267);
            this.grpAnimalInfo.TabIndex = 1;
            this.grpAnimalInfo.TabStop = false;
            this.grpAnimalInfo.Text = "Animal Information";
            // 
            // txtAnimalInfo
            // 
            this.txtAnimalInfo.Location = new System.Drawing.Point(7, 26);
            this.txtAnimalInfo.Multiline = true;
            this.txtAnimalInfo.Name = "txtAnimalInfo";
            this.txtAnimalInfo.ReadOnly = true;
            this.txtAnimalInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAnimalInfo.Size = new System.Drawing.Size(577, 234);
            this.txtAnimalInfo.TabIndex = 0;
            // 
            // pbxAnimal
            // 
            this.pbxAnimal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbxAnimal.Location = new System.Drawing.Point(439, 45);
            this.pbxAnimal.Margin = new System.Windows.Forms.Padding(4);
            this.pbxAnimal.Name = "pbxAnimal";
            this.pbxAnimal.Size = new System.Drawing.Size(277, 188);
            this.pbxAnimal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbxAnimal.TabIndex = 2;
            this.pbxAnimal.TabStop = false;
            // 
            // btnLoadImage
            // 
            this.btnLoadImage.Location = new System.Drawing.Point(477, 264);
            this.btnLoadImage.Margin = new System.Windows.Forms.Padding(4);
            this.btnLoadImage.Name = "btnLoadImage";
            this.btnLoadImage.Size = new System.Drawing.Size(195, 53);
            this.btnLoadImage.TabIndex = 3;
            this.btnLoadImage.Text = "Load Image";
            this.btnLoadImage.Click += new System.EventHandler(this.btnLoadImage_Click);
            // 
            // grpLINQ
            // 
            this.grpLINQ.Controls.Add(this.btnSearch);
            this.grpLINQ.Controls.Add(this.txtSearchId);
            this.grpLINQ.Controls.Add(this.lblSearchId);
            this.grpLINQ.Controls.Add(this.btnFilter);
            this.grpLINQ.Controls.Add(this.txtMaxAge);
            this.grpLINQ.Controls.Add(this.lblMaxAge);
            this.grpLINQ.Controls.Add(this.txtMinAge);
            this.grpLINQ.Controls.Add(this.lblMinAge);
            this.grpLINQ.Controls.Add(this.btnAverageAge);
            this.grpLINQ.Controls.Add(this.btnSort);
            this.grpLINQ.Location = new System.Drawing.Point(656, 787);
            this.grpLINQ.Name = "grpLINQ";
            this.grpLINQ.Size = new System.Drawing.Size(420, 228);
            this.grpLINQ.TabIndex = 4;
            this.grpLINQ.TabStop = false;
            this.grpLINQ.Text = "Filtering";
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(227, 174);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(170, 36);
            this.btnSearch.TabIndex = 9;
            this.btnSearch.Text = "Search by ID";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearchId
            // 
            this.txtSearchId.Location = new System.Drawing.Point(81, 179);
            this.txtSearchId.Name = "txtSearchId";
            this.txtSearchId.Size = new System.Drawing.Size(136, 26);
            this.txtSearchId.TabIndex = 8;
            // 
            // lblSearchId
            // 
            this.lblSearchId.AutoSize = true;
            this.lblSearchId.Location = new System.Drawing.Point(37, 182);
            this.lblSearchId.Name = "lblSearchId";
            this.lblSearchId.Size = new System.Drawing.Size(30, 20);
            this.lblSearchId.TabIndex = 7;
            this.lblSearchId.Text = "ID:";
            // 
            // btnFilter
            // 
            this.btnFilter.Location = new System.Drawing.Point(227, 103);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(170, 43);
            this.btnFilter.TabIndex = 6;
            this.btnFilter.Text = "Filter by Age";
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // txtMaxAge
            // 
            this.txtMaxAge.Location = new System.Drawing.Point(177, 107);
            this.txtMaxAge.Name = "txtMaxAge";
            this.txtMaxAge.Size = new System.Drawing.Size(40, 26);
            this.txtMaxAge.TabIndex = 5;
            // 
            // lblMaxAge
            // 
            this.lblMaxAge.AutoSize = true;
            this.lblMaxAge.Location = new System.Drawing.Point(132, 110);
            this.lblMaxAge.Name = "lblMaxAge";
            this.lblMaxAge.Size = new System.Drawing.Size(42, 20);
            this.lblMaxAge.TabIndex = 4;
            this.lblMaxAge.Text = "Max:";
            // 
            // txtMinAge
            // 
            this.txtMinAge.Location = new System.Drawing.Point(81, 107);
            this.txtMinAge.Name = "txtMinAge";
            this.txtMinAge.Size = new System.Drawing.Size(40, 26);
            this.txtMinAge.TabIndex = 3;
            // 
            // lblMinAge
            // 
            this.lblMinAge.AutoSize = true;
            this.lblMinAge.Location = new System.Drawing.Point(37, 110);
            this.lblMinAge.Name = "lblMinAge";
            this.lblMinAge.Size = new System.Drawing.Size(38, 20);
            this.lblMinAge.TabIndex = 2;
            this.lblMinAge.Text = "Min:";
            // 
            // btnAverageAge
            // 
            this.btnAverageAge.Location = new System.Drawing.Point(217, 32);
            this.btnAverageAge.Name = "btnAverageAge";
            this.btnAverageAge.Size = new System.Drawing.Size(180, 39);
            this.btnAverageAge.TabIndex = 1;
            this.btnAverageAge.Text = "Show Average Age";
            this.btnAverageAge.Click += new System.EventHandler(this.btnAverageAge_Click);
            // 
            // btnSort
            // 
            this.btnSort.Location = new System.Drawing.Point(31, 32);
            this.btnSort.Name = "btnSort";
            this.btnSort.Size = new System.Drawing.Size(180, 39);
            this.btnSort.TabIndex = 0;
            this.btnSort.Text = "Sort (Name && Age)";
            this.btnSort.Click += new System.EventHandler(this.btnSort_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1266, 1027);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnChange);
            this.Controls.Add(this.lstRegisteredAnimals);
            this.Controls.Add(this.grpAnimalInfo);
            this.Controls.Add(this.grpNewAnimal);
            this.Controls.Add(this.grpLINQ);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EAMS - Animal Management System";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.grpNewAnimal.ResumeLayout(false);
            this.grpNewAnimal.PerformLayout();
            this.grpAnimalInfo.ResumeLayout(false);
            this.grpAnimalInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxAnimal)).EndInit();
            this.grpLINQ.ResumeLayout(false);
            this.grpLINQ.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuFileExit;
        private System.Windows.Forms.ToolStripMenuItem mnuHelp;
        private System.Windows.Forms.ToolStripMenuItem mnuHelpAbout;
        private System.Windows.Forms.GroupBox grpNewAnimal;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.Label lblWeight;
        private System.Windows.Forms.TextBox txtWeight;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.ComboBox cmbGender;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ListBox lstCategories;
        private System.Windows.Forms.Label lblSpecies;
        private System.Windows.Forms.ListBox lstSpecies;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.GroupBox grpAnimalInfo;
        private System.Windows.Forms.CheckBox chkListAll;
        private System.Windows.Forms.PictureBox pbxAnimal;
        private System.Windows.Forms.Button btnLoadImage;
        private System.Windows.Forms.ListBox lstRegisteredAnimals;
        private System.Windows.Forms.Button btnChange;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TextBox txtAnimalInfo;
        private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveAsToolStripMenuItem;
        private System.Windows.Forms.GroupBox grpLINQ;
        private System.Windows.Forms.Button btnSort;
        private System.Windows.Forms.Button btnAverageAge;
        private System.Windows.Forms.Label lblMinAge;
        private System.Windows.Forms.TextBox txtMinAge;
        private System.Windows.Forms.Label lblMaxAge;
        private System.Windows.Forms.TextBox txtMaxAge;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Label lblSearchId;
        private System.Windows.Forms.TextBox txtSearchId;
        private System.Windows.Forms.Button btnSearch;
    }
}