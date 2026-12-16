namespace Project02
{
    partial class UC_Admin_control_Customers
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
            this.pnlShowed = new System.Windows.Forms.Panel();
            this.dgvcustomer = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlInput = new System.Windows.Forms.Panel();
            this.btnShowDetails = new System.Windows.Forms.Button();
            this.pnlControls = new System.Windows.Forms.Panel();
            this.txtSearchphone = new System.Windows.Forms.TextBox();
            this.txtSearchName = new System.Windows.Forms.TextBox();
            this.txtsearchID = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlSearchid = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTop = new System.Windows.Forms.Label();
            this.pnlShowed.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvcustomer)).BeginInit();
            this.pnlInput.SuspendLayout();
            this.pnlControls.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlShowed
            // 
            this.pnlShowed.Controls.Add(this.dgvcustomer);
            this.pnlShowed.Controls.Add(this.pnlInput);
            this.pnlShowed.Controls.Add(this.pnlTop);
            this.pnlShowed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlShowed.Location = new System.Drawing.Point(0, 0);
            this.pnlShowed.Name = "pnlShowed";
            this.pnlShowed.Size = new System.Drawing.Size(801, 650);
            this.pnlShowed.TabIndex = 1;
            // 
            // dgvcustomer
            // 
            this.dgvcustomer.AllowUserToAddRows = false;
            this.dgvcustomer.AllowUserToDeleteRows = false;
            this.dgvcustomer.AllowUserToResizeColumns = false;
            this.dgvcustomer.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvcustomer.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvcustomer.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4});
            this.dgvcustomer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvcustomer.Location = new System.Drawing.Point(0, 168);
            this.dgvcustomer.Name = "dgvcustomer";
            this.dgvcustomer.ReadOnly = true;
            this.dgvcustomer.RowHeadersWidth = 49;
            this.dgvcustomer.RowTemplate.Height = 24;
            this.dgvcustomer.Size = new System.Drawing.Size(801, 482);
            this.dgvcustomer.TabIndex = 2;
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "CustomerID";
            this.Column1.HeaderText = "Customer ID";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.DataPropertyName = "CustomerName";
            this.Column2.HeaderText = "Customer Name";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column3
            // 
            this.Column3.DataPropertyName = "Phone";
            this.Column3.HeaderText = "Phone";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // Column4
            // 
            this.Column4.DataPropertyName = "Email";
            this.Column4.HeaderText = "Email";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            // 
            // pnlInput
            // 
            this.pnlInput.Controls.Add(this.btnShowDetails);
            this.pnlInput.Controls.Add(this.pnlControls);
            this.pnlInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlInput.Location = new System.Drawing.Point(0, 50);
            this.pnlInput.Name = "pnlInput";
            this.pnlInput.Size = new System.Drawing.Size(801, 118);
            this.pnlInput.TabIndex = 1;
            // 
            // btnShowDetails
            // 
            this.btnShowDetails.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnShowDetails.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnShowDetails.Location = new System.Drawing.Point(0, 92);
            this.btnShowDetails.Name = "btnShowDetails";
            this.btnShowDetails.Size = new System.Drawing.Size(801, 26);
            this.btnShowDetails.TabIndex = 1;
            this.btnShowDetails.Text = "Show Details>>>";
            this.btnShowDetails.UseVisualStyleBackColor = false;
            this.btnShowDetails.Click += new System.EventHandler(this.btnShowDetails_Click);
            // 
            // pnlControls
            // 
            this.pnlControls.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlControls.Controls.Add(this.txtSearchphone);
            this.pnlControls.Controls.Add(this.txtSearchName);
            this.pnlControls.Controls.Add(this.txtsearchID);
            this.pnlControls.Controls.Add(this.label3);
            this.pnlControls.Controls.Add(this.label2);
            this.pnlControls.Controls.Add(this.pnlSearchid);
            this.pnlControls.Controls.Add(this.label4);
            this.pnlControls.Location = new System.Drawing.Point(0, 6);
            this.pnlControls.Name = "pnlControls";
            this.pnlControls.Size = new System.Drawing.Size(801, 74);
            this.pnlControls.TabIndex = 0;
            // 
            // txtSearchphone
            // 
            this.txtSearchphone.Location = new System.Drawing.Point(576, 36);
            this.txtSearchphone.Name = "txtSearchphone";
            this.txtSearchphone.Size = new System.Drawing.Size(194, 22);
            this.txtSearchphone.TabIndex = 37;
            this.txtSearchphone.TextChanged += new System.EventHandler(this.txtSearchphone_TextChanged);
            // 
            // txtSearchName
            // 
            this.txtSearchName.Location = new System.Drawing.Point(274, 36);
            this.txtSearchName.Name = "txtSearchName";
            this.txtSearchName.Size = new System.Drawing.Size(222, 22);
            this.txtSearchName.TabIndex = 36;
            this.txtSearchName.TextChanged += new System.EventHandler(this.txtSearchName_TextChanged);
            // 
            // txtsearchID
            // 
            this.txtsearchID.Location = new System.Drawing.Point(14, 36);
            this.txtsearchID.Name = "txtsearchID";
            this.txtsearchID.Size = new System.Drawing.Size(164, 22);
            this.txtsearchID.TabIndex = 35;
            this.txtsearchID.TextChanged += new System.EventHandler(this.txtsearchID_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label3.Location = new System.Drawing.Point(593, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(161, 16);
            this.label3.TabIndex = 34;
            this.label3.Text = "Search by Phone Number";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label2.Location = new System.Drawing.Point(328, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(109, 16);
            this.label2.TabIndex = 33;
            this.label2.Text = "Search By Name";
            // 
            // pnlSearchid
            // 
            this.pnlSearchid.AutoSize = true;
            this.pnlSearchid.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.pnlSearchid.Location = new System.Drawing.Point(48, 16);
            this.pnlSearchid.Name = "pnlSearchid";
            this.pnlSearchid.Size = new System.Drawing.Size(84, 16);
            this.pnlSearchid.TabIndex = 32;
            this.pnlSearchid.Text = "Search by ID";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(55, 253);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(0, 16);
            this.label4.TabIndex = 31;
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.lblTop);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(801, 50);
            this.pnlTop.TabIndex = 0;
            // 
            // lblTop
            // 
            this.lblTop.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTop.AutoSize = true;
            this.lblTop.Font = new System.Drawing.Font("Microsoft YaHei", 16.27826F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTop.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTop.Location = new System.Drawing.Point(278, 13);
            this.lblTop.Name = "lblTop";
            this.lblTop.Size = new System.Drawing.Size(228, 34);
            this.lblTop.TabIndex = 3;
            this.lblTop.Text = "View Customers";
            // 
            // UC_Admin_control_Customers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlShowed);
            this.Name = "UC_Admin_control_Customers";
            this.Size = new System.Drawing.Size(801, 650);
            this.pnlShowed.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvcustomer)).EndInit();
            this.pnlInput.ResumeLayout(false);
            this.pnlControls.ResumeLayout(false);
            this.pnlControls.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlShowed;
        private System.Windows.Forms.DataGridView dgvcustomer;
        private System.Windows.Forms.Panel pnlInput;
        private System.Windows.Forms.Panel pnlControls;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTop;
        private System.Windows.Forms.TextBox txtSearchphone;
        private System.Windows.Forms.TextBox txtSearchName;
        private System.Windows.Forms.TextBox txtsearchID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label pnlSearchid;
        private System.Windows.Forms.Button btnShowDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
    }
}
