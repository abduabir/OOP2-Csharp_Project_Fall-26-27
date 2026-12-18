namespace Project02
{
    partial class UC_Staffs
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
            this.dgvStaff = new System.Windows.Forms.DataGridView();
            this.pnlInput = new System.Windows.Forms.Panel();
            this.pnlFormContent = new System.Windows.Forms.Panel();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtSalary = new System.Windows.Forms.TextBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnShowDetails = new System.Windows.Forms.Button();
            this.txtSearchPhone = new System.Windows.Forms.TextBox();
            this.txtSearchName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblTurfType = new System.Windows.Forms.Label();
            this.lblTurfName = new System.Windows.Forms.Label();
            this.pnlPlainLebel = new System.Windows.Forms.Panel();
            this.lblTop = new System.Windows.Forms.Label();
            this.TurfID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTurfsMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStaff)).BeginInit();
            this.pnlInput.SuspendLayout();
            this.pnlFormContent.SuspendLayout();
            this.pnlPlainLebel.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTurfsMain
            // 
            this.pnlTurfsMain.Controls.Add(this.dgvStaff);
            this.pnlTurfsMain.Controls.Add(this.pnlInput);
            this.pnlTurfsMain.Controls.Add(this.pnlPlainLebel);
            this.pnlTurfsMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTurfsMain.Location = new System.Drawing.Point(0, 0);
            this.pnlTurfsMain.Margin = new System.Windows.Forms.Padding(0);
            this.pnlTurfsMain.Name = "pnlTurfsMain";
            this.pnlTurfsMain.Size = new System.Drawing.Size(801, 650);
            this.pnlTurfsMain.TabIndex = 2;
            // 
            // dgvStaff
            // 
            this.dgvStaff.AllowUserToAddRows = false;
            this.dgvStaff.AllowUserToDeleteRows = false;
            this.dgvStaff.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStaff.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStaff.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.TurfID,
            this.Column1,
            this.Column2,
            this.Column3});
            this.dgvStaff.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStaff.Location = new System.Drawing.Point(0, 360);
            this.dgvStaff.Margin = new System.Windows.Forms.Padding(4);
            this.dgvStaff.Name = "dgvStaff";
            this.dgvStaff.ReadOnly = true;
            this.dgvStaff.RowHeadersWidth = 49;
            this.dgvStaff.RowTemplate.Height = 24;
            this.dgvStaff.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStaff.Size = new System.Drawing.Size(801, 290);
            this.dgvStaff.TabIndex = 2;
            this.dgvStaff.DoubleClick += new System.EventHandler(this.dgvStaff_DoubleClick);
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
            // 
            // pnlFormContent
            // 
            this.pnlFormContent.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlFormContent.Controls.Add(this.txtPassword);
            this.pnlFormContent.Controls.Add(this.txtSalary);
            this.pnlFormContent.Controls.Add(this.btnUpdate);
            this.pnlFormContent.Controls.Add(this.btnShowDetails);
            this.pnlFormContent.Controls.Add(this.txtSearchPhone);
            this.pnlFormContent.Controls.Add(this.txtSearchName);
            this.pnlFormContent.Controls.Add(this.label2);
            this.pnlFormContent.Controls.Add(this.label5);
            this.pnlFormContent.Controls.Add(this.btnDelete);
            this.pnlFormContent.Controls.Add(this.btnClear);
            this.pnlFormContent.Controls.Add(this.btnAdd);
            this.pnlFormContent.Controls.Add(this.txtID);
            this.pnlFormContent.Controls.Add(this.label1);
            this.pnlFormContent.Controls.Add(this.txtPhone);
            this.pnlFormContent.Controls.Add(this.txtName);
            this.pnlFormContent.Controls.Add(this.label4);
            this.pnlFormContent.Controls.Add(this.label3);
            this.pnlFormContent.Controls.Add(this.lblTurfType);
            this.pnlFormContent.Controls.Add(this.lblTurfName);
            this.pnlFormContent.Location = new System.Drawing.Point(15, 6);
            this.pnlFormContent.Name = "pnlFormContent";
            this.pnlFormContent.Size = new System.Drawing.Size(770, 298);
            this.pnlFormContent.TabIndex = 16;
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(140, 195);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(205, 22);
            this.txtPassword.TabIndex = 48;
            // 
            // txtSalary
            // 
            this.txtSalary.Location = new System.Drawing.Point(140, 145);
            this.txtSalary.Name = "txtSalary";
            this.txtSalary.Size = new System.Drawing.Size(205, 22);
            this.txtSalary.TabIndex = 47;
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
            // txtSearchPhone
            // 
            this.txtSearchPhone.Location = new System.Drawing.Point(514, 248);
            this.txtSearchPhone.Name = "txtSearchPhone";
            this.txtSearchPhone.Size = new System.Drawing.Size(194, 22);
            this.txtSearchPhone.TabIndex = 43;
            this.txtSearchPhone.TextChanged += new System.EventHandler(this.txtSearchPhone_TextChanged);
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
            this.label2.Size = new System.Drawing.Size(110, 16);
            this.label2.TabIndex = 40;
            this.label2.Text = "Search by Phone";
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
            this.label1.Size = new System.Drawing.Size(49, 16);
            this.label1.TabIndex = 22;
            this.label1.Text = "Staff ID";
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(140, 98);
            this.txtPhone.MaxLength = 11;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(205, 22);
            this.txtPhone.TabIndex = 19;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(140, 52);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(205, 22);
            this.txtName.TabIndex = 18;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(24, 198);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 16);
            this.label4.TabIndex = 17;
            this.label4.Text = "Password";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(24, 151);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 16);
            this.label3.TabIndex = 16;
            this.label3.Text = "Salary";
            // 
            // lblTurfType
            // 
            this.lblTurfType.AutoSize = true;
            this.lblTurfType.Location = new System.Drawing.Point(24, 101);
            this.lblTurfType.Name = "lblTurfType";
            this.lblTurfType.Size = new System.Drawing.Size(97, 16);
            this.lblTurfType.TabIndex = 15;
            this.lblTurfType.Text = "Phone Number";
            // 
            // lblTurfName
            // 
            this.lblTurfName.AutoSize = true;
            this.lblTurfName.Location = new System.Drawing.Point(24, 55);
            this.lblTurfName.Name = "lblTurfName";
            this.lblTurfName.Size = new System.Drawing.Size(73, 16);
            this.lblTurfName.TabIndex = 14;
            this.lblTurfName.Text = "Staff Name";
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
            this.lblTop.Location = new System.Drawing.Point(290, 12);
            this.lblTop.Name = "lblTop";
            this.lblTop.Size = new System.Drawing.Size(206, 34);
            this.lblTop.TabIndex = 2;
            this.lblTop.Text = "Manage Staffs";
            // 
            // TurfID
            // 
            this.TurfID.DataPropertyName = "UserID";
            this.TurfID.HeaderText = "Staff ID";
            this.TurfID.MinimumWidth = 6;
            this.TurfID.Name = "TurfID";
            this.TurfID.ReadOnly = true;
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "UserName";
            this.Column1.HeaderText = "Staff Name";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.DataPropertyName = "Phone";
            this.Column2.HeaderText = "Phone Number";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column3
            // 
            this.Column3.DataPropertyName = "Salary";
            this.Column3.HeaderText = "Salary";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // UC_Staffs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlTurfsMain);
            this.Name = "UC_Staffs";
            this.Size = new System.Drawing.Size(801, 650);
            this.pnlTurfsMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStaff)).EndInit();
            this.pnlInput.ResumeLayout(false);
            this.pnlFormContent.ResumeLayout(false);
            this.pnlFormContent.PerformLayout();
            this.pnlPlainLebel.ResumeLayout(false);
            this.pnlPlainLebel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTurfsMain;
        private System.Windows.Forms.DataGridView dgvStaff;
        private System.Windows.Forms.Panel pnlInput;
        private System.Windows.Forms.Panel pnlFormContent;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnShowDetails;
        private System.Windows.Forms.TextBox txtSearchPhone;
        private System.Windows.Forms.TextBox txtSearchName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblTurfType;
        private System.Windows.Forms.Label lblTurfName;
        private System.Windows.Forms.Panel pnlPlainLebel;
        private System.Windows.Forms.Label lblTop;
        private System.Windows.Forms.TextBox txtSalary;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.DataGridViewTextBoxColumn TurfID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
    }
}
