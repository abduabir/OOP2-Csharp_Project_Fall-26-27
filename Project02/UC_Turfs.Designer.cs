namespace Project02
{
    partial class UC_Turfs
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlTurfsMain = new System.Windows.Forms.Panel();
            this.dgvTurf = new System.Windows.Forms.DataGridView();
            this.TurfID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlInput = new System.Windows.Forms.Panel();
            this.pnlFormContent = new System.Windows.Forms.Panel();
            this.btnShowDetails = new System.Windows.Forms.Button();
            this.txtSearchType = new System.Windows.Forms.TextBox();
            this.txtSearchName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.cmbTurftype = new System.Windows.Forms.ComboBox();
            this.txthourlyrate = new System.Windows.Forms.TextBox();
            this.txtTurfName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblTurfType = new System.Windows.Forms.Label();
            this.lblTurfName = new System.Windows.Forms.Label();
            this.pnlPlainLebel = new System.Windows.Forms.Panel();
            this.lblTop = new System.Windows.Forms.Label();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.lblhourlyrate = new System.Windows.Forms.Label();
            this.pnlTurfsMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTurf)).BeginInit();
            this.pnlInput.SuspendLayout();
            this.pnlFormContent.SuspendLayout();
            this.pnlPlainLebel.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTurfsMain
            // 
            this.pnlTurfsMain.Controls.Add(this.dgvTurf);
            this.pnlTurfsMain.Controls.Add(this.pnlInput);
            this.pnlTurfsMain.Controls.Add(this.pnlPlainLebel);
            this.pnlTurfsMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTurfsMain.Location = new System.Drawing.Point(0, 0);
            this.pnlTurfsMain.Margin = new System.Windows.Forms.Padding(0);
            this.pnlTurfsMain.Name = "pnlTurfsMain";
            this.pnlTurfsMain.Size = new System.Drawing.Size(801, 550);
            this.pnlTurfsMain.TabIndex = 1;
            // 
            // dgvTurf
            // 
            this.dgvTurf.AllowUserToAddRows = false;
            this.dgvTurf.AllowUserToDeleteRows = false;
            this.dgvTurf.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTurf.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTurf.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.TurfID,
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4});
            this.dgvTurf.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTurf.Location = new System.Drawing.Point(0, 360);
            this.dgvTurf.Margin = new System.Windows.Forms.Padding(4);
            this.dgvTurf.Name = "dgvTurf";
            this.dgvTurf.ReadOnly = true;
            this.dgvTurf.RowHeadersWidth = 49;
            this.dgvTurf.RowTemplate.Height = 24;
            this.dgvTurf.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTurf.Size = new System.Drawing.Size(801, 190);
            this.dgvTurf.TabIndex = 2;
            this.dgvTurf.DoubleClick += new System.EventHandler(this.dgvTurf_DoubleClick);
            // 
            // TurfID
            // 
            this.TurfID.DataPropertyName = "TurfID";
            this.TurfID.HeaderText = "Turf Id";
            this.TurfID.MinimumWidth = 6;
            this.TurfID.Name = "TurfID";
            this.TurfID.ReadOnly = true;
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "TurfName";
            this.Column1.HeaderText = "Turf Name";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.DataPropertyName = "TurfType";
            this.Column2.HeaderText = "Turf Type";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column3
            // 
            this.Column3.DataPropertyName = "HourlyRate";
            this.Column3.HeaderText = "Hourly Rate";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // Column4
            // 
            this.Column4.DataPropertyName = "Status";
            this.Column4.HeaderText = "Status";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            // 
            // pnlInput
            // 
            this.pnlInput.Controls.Add(this.pnlFormContent);
            this.pnlInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlInput.Location = new System.Drawing.Point(0, 56);
            this.pnlInput.Margin = new System.Windows.Forms.Padding(0);
            this.pnlInput.Name = "pnlInput";
            this.pnlInput.Size = new System.Drawing.Size(801, 304);
            this.pnlInput.TabIndex = 1;
            this.pnlInput.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // pnlFormContent
            // 
            this.pnlFormContent.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlFormContent.Controls.Add(this.lblhourlyrate);
            this.pnlFormContent.Controls.Add(this.btnUpdate);
            this.pnlFormContent.Controls.Add(this.btnShowDetails);
            this.pnlFormContent.Controls.Add(this.txtSearchType);
            this.pnlFormContent.Controls.Add(this.txtSearchName);
            this.pnlFormContent.Controls.Add(this.label2);
            this.pnlFormContent.Controls.Add(this.label5);
            this.pnlFormContent.Controls.Add(this.btnDelete);
            this.pnlFormContent.Controls.Add(this.btnClear);
            this.pnlFormContent.Controls.Add(this.btnAdd);
            this.pnlFormContent.Controls.Add(this.txtID);
            this.pnlFormContent.Controls.Add(this.label1);
            this.pnlFormContent.Controls.Add(this.cmbStatus);
            this.pnlFormContent.Controls.Add(this.cmbTurftype);
            this.pnlFormContent.Controls.Add(this.txthourlyrate);
            this.pnlFormContent.Controls.Add(this.txtTurfName);
            this.pnlFormContent.Controls.Add(this.label4);
            this.pnlFormContent.Controls.Add(this.label3);
            this.pnlFormContent.Controls.Add(this.lblTurfType);
            this.pnlFormContent.Controls.Add(this.lblTurfName);
            this.pnlFormContent.Location = new System.Drawing.Point(15, 6);
            this.pnlFormContent.Name = "pnlFormContent";
            this.pnlFormContent.Size = new System.Drawing.Size(770, 298);
            this.pnlFormContent.TabIndex = 16;
            // 
            // btnShowDetails
            // 
            this.btnShowDetails.BackColor = System.Drawing.Color.CornflowerBlue;
            this.btnShowDetails.Location = new System.Drawing.Point(27, 240);
            this.btnShowDetails.Name = "btnShowDetails";
            this.btnShowDetails.Size = new System.Drawing.Size(184, 30);
            this.btnShowDetails.TabIndex = 44;
            this.btnShowDetails.Text = "Show Turf Details>>>";
            this.btnShowDetails.UseVisualStyleBackColor = false;
            this.btnShowDetails.Click += new System.EventHandler(this.btnShowDetails_Click);
            // 
            // txtSearchType
            // 
            this.txtSearchType.Location = new System.Drawing.Point(514, 248);
            this.txtSearchType.Name = "txtSearchType";
            this.txtSearchType.Size = new System.Drawing.Size(194, 22);
            this.txtSearchType.TabIndex = 43;
            this.txtSearchType.TextChanged += new System.EventHandler(this.txtSearchType_TextChanged);
            // 
            // txtSearchName
            // 
            this.txtSearchName.Location = new System.Drawing.Point(246, 248);
            this.txtSearchName.Name = "txtSearchName";
            this.txtSearchName.Size = new System.Drawing.Size(222, 22);
            this.txtSearchName.TabIndex = 42;
            this.txtSearchName.TextChanged += new System.EventHandler(this.txtSearchName_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label2.Location = new System.Drawing.Point(555, 228);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 16);
            this.label2.TabIndex = 40;
            this.label2.Text = "Search by Type";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label5.Location = new System.Drawing.Point(300, 228);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(109, 16);
            this.label5.TabIndex = 39;
            this.label5.Text = "Search By Name";
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Firebrick;
            this.btnDelete.Location = new System.Drawing.Point(569, 120);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(150, 35);
            this.btnDelete.TabIndex = 27;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Goldenrod;
            this.btnClear.Location = new System.Drawing.Point(569, 65);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(150, 35);
            this.btnClear.TabIndex = 26;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.SeaGreen;
            this.btnAdd.Location = new System.Drawing.Point(390, 65);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(150, 35);
            this.btnAdd.TabIndex = 24;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(140, 5);
            this.txtID.Name = "txtID";
            this.txtID.ReadOnly = true;
            this.txtID.Size = new System.Drawing.Size(205, 22);
            this.txtID.TabIndex = 23;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(24, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 16);
            this.label1.TabIndex = 22;
            this.label1.Text = "Turf ID";
            // 
            // cmbStatus
            // 
            this.cmbStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "Active",
            "Maintenance"});
            this.cmbStatus.Location = new System.Drawing.Point(140, 195);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(205, 24);
            this.cmbStatus.TabIndex = 21;
            this.cmbStatus.Leave += new System.EventHandler(this.cmbStatus_Leave);
            // 
            // cmbTurftype
            // 
            this.cmbTurftype.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTurftype.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbTurftype.FormattingEnabled = true;
            this.cmbTurftype.Items.AddRange(new object[] {
            "Football",
            "Cricket",
            "Tenis",
            "Badminton"});
            this.cmbTurftype.Location = new System.Drawing.Point(140, 101);
            this.cmbTurftype.Name = "cmbTurftype";
            this.cmbTurftype.Size = new System.Drawing.Size(205, 24);
            this.cmbTurftype.TabIndex = 20;
            this.cmbTurftype.Leave += new System.EventHandler(this.cmbTurftype_Leave);
            // 
            // txthourlyrate
            // 
            this.txthourlyrate.Location = new System.Drawing.Point(140, 148);
            this.txthourlyrate.Name = "txthourlyrate";
            this.txthourlyrate.Size = new System.Drawing.Size(205, 22);
            this.txthourlyrate.TabIndex = 19;
            this.txthourlyrate.TextChanged += new System.EventHandler(this.txthourlyrate_TextChanged);
            // 
            // txtTurfName
            // 
            this.txtTurfName.Location = new System.Drawing.Point(140, 52);
            this.txtTurfName.Name = "txtTurfName";
            this.txtTurfName.Size = new System.Drawing.Size(205, 22);
            this.txtTurfName.TabIndex = 18;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(24, 198);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 16);
            this.label4.TabIndex = 17;
            this.label4.Text = "Status";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(24, 151);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 16);
            this.label3.TabIndex = 16;
            this.label3.Text = "Hourly rate";
            // 
            // lblTurfType
            // 
            this.lblTurfType.AutoSize = true;
            this.lblTurfType.Location = new System.Drawing.Point(24, 101);
            this.lblTurfType.Name = "lblTurfType";
            this.lblTurfType.Size = new System.Drawing.Size(65, 16);
            this.lblTurfType.TabIndex = 15;
            this.lblTurfType.Text = "Turf Type";
            // 
            // lblTurfName
            // 
            this.lblTurfName.AutoSize = true;
            this.lblTurfName.Location = new System.Drawing.Point(24, 55);
            this.lblTurfName.Name = "lblTurfName";
            this.lblTurfName.Size = new System.Drawing.Size(70, 16);
            this.lblTurfName.TabIndex = 14;
            this.lblTurfName.Text = "Turf Name";
            // 
            // pnlPlainLebel
            // 
            this.pnlPlainLebel.Controls.Add(this.lblTop);
            this.pnlPlainLebel.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPlainLebel.Location = new System.Drawing.Point(0, 0);
            this.pnlPlainLebel.Name = "pnlPlainLebel";
            this.pnlPlainLebel.Size = new System.Drawing.Size(801, 56);
            this.pnlPlainLebel.TabIndex = 0;
            // 
            // lblTop
            // 
            this.lblTop.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTop.AutoSize = true;
            this.lblTop.Font = new System.Drawing.Font("Microsoft YaHei", 16.27826F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTop.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTop.Location = new System.Drawing.Point(294, 22);
            this.lblTop.Name = "lblTop";
            this.lblTop.Size = new System.Drawing.Size(197, 34);
            this.lblTop.TabIndex = 2;
            this.lblTop.Text = "Manage Turfs";
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnUpdate.Location = new System.Drawing.Point(390, 120);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(150, 37);
            this.btnUpdate.TabIndex = 45;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // lblhourlyrate
            // 
            this.lblhourlyrate.AutoSize = true;
            this.lblhourlyrate.Font = new System.Drawing.Font("Microsoft Tai Le", 8.139131F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblhourlyrate.ForeColor = System.Drawing.Color.Firebrick;
            this.lblhourlyrate.Location = new System.Drawing.Point(157, 173);
            this.lblhourlyrate.Name = "lblhourlyrate";
            this.lblhourlyrate.Size = new System.Drawing.Size(188, 16);
            this.lblhourlyrate.TabIndex = 46;
            this.lblhourlyrate.Text = "[Enter Valid Amount (Numeric)]";
            this.lblhourlyrate.Visible = false;
            // 
            // UC_Turfs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlTurfsMain);
            this.Name = "UC_Turfs";
            this.Size = new System.Drawing.Size(801, 550);
            this.pnlTurfsMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTurf)).EndInit();
            this.pnlInput.ResumeLayout(false);
            this.pnlFormContent.ResumeLayout(false);
            this.pnlFormContent.PerformLayout();
            this.pnlPlainLebel.ResumeLayout(false);
            this.pnlPlainLebel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnlTurfsMain;
        private System.Windows.Forms.Panel pnlPlainLebel;
        private System.Windows.Forms.Panel pnlInput;
        private System.Windows.Forms.DataGridView dgvTurf;
        private System.Windows.Forms.Panel pnlFormContent;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.ComboBox cmbTurftype;
        private System.Windows.Forms.TextBox txthourlyrate;
        private System.Windows.Forms.TextBox txtTurfName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblTurfType;
        private System.Windows.Forms.Label lblTurfName;
        private System.Windows.Forms.Label lblTop;
        private System.Windows.Forms.DataGridViewTextBoxColumn TurfID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.Button btnShowDetails;
        private System.Windows.Forms.TextBox txtSearchType;
        private System.Windows.Forms.TextBox txtSearchName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Label lblhourlyrate;
    }
}
