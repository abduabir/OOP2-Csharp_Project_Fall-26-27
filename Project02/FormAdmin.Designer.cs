namespace Project02
{
    partial class FormAdmin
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblUserName = new System.Windows.Forms.Label();
            this.btnLogOut = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTurfpro = new System.Windows.Forms.Label();
            this.pnlbuttons = new System.Windows.Forms.Panel();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnBookings = new System.Windows.Forms.Button();
            this.btnTurfs = new System.Windows.Forms.Button();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnStaffs = new System.Windows.Forms.Button();
            this.oOP2_databaseDataSet = new Project02.OOP2_databaseDataSet();
            this.oOP2_databaseDataSet1 = new Project02.OOP2_databaseDataSet1();
            this.turfBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.turfTableAdapter = new Project02.OOP2_databaseDataSet1TableAdapters.TurfTableAdapter();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pnlShowed = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.pnlbuttons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.oOP2_databaseDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.oOP2_databaseDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.turfBindingSource)).BeginInit();
            this.pnlShowed.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblUserName
            // 
            this.lblUserName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new System.Drawing.Font("Microsoft YaHei", 11.89565F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserName.ForeColor = System.Drawing.Color.DarkRed;
            this.lblUserName.Location = new System.Drawing.Point(259, 18);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(265, 26);
            this.lblUserName.TabIndex = 0;
            this.lblUserName.Text = "Welcome To Admin Panel ";
            this.lblUserName.Click += new System.EventHandler(this.lblUserName_Click);
            // 
            // btnLogOut
            // 
            this.btnLogOut.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnLogOut.Font = new System.Drawing.Font("Century", 11.89565F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogOut.Location = new System.Drawing.Point(857, 0);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Size = new System.Drawing.Size(125, 55);
            this.btnLogOut.TabIndex = 1;
            this.btnLogOut.Text = "Log Out";
            this.btnLogOut.UseVisualStyleBackColor = true;
            this.btnLogOut.Click += new System.EventHandler(this.btnLogOut_Click_1);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.panel1.Controls.Add(this.lblTurfpro);
            this.panel1.Controls.Add(this.btnLogOut);
            this.panel1.Controls.Add(this.lblUserName);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(982, 55);
            this.panel1.TabIndex = 2;
            // 
            // lblTurfpro
            // 
            this.lblTurfpro.AutoSize = true;
            this.lblTurfpro.Font = new System.Drawing.Font("Broadway", 20.03478F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTurfpro.Location = new System.Drawing.Point(12, 9);
            this.lblTurfpro.Name = "lblTurfpro";
            this.lblTurfpro.Size = new System.Drawing.Size(169, 36);
            this.lblTurfpro.TabIndex = 12;
            this.lblTurfpro.Text = "TurfPRO";
            // 
            // pnlbuttons
            // 
            this.pnlbuttons.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pnlbuttons.Controls.Add(this.btnDashboard);
            this.pnlbuttons.Controls.Add(this.btnBookings);
            this.pnlbuttons.Controls.Add(this.btnTurfs);
            this.pnlbuttons.Controls.Add(this.btnCustomers);
            this.pnlbuttons.Controls.Add(this.btnStaffs);
            this.pnlbuttons.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlbuttons.Location = new System.Drawing.Point(0, 55);
            this.pnlbuttons.Name = "pnlbuttons";
            this.pnlbuttons.Size = new System.Drawing.Size(181, 550);
            this.pnlbuttons.TabIndex = 3;
            // 
            // btnDashboard
            // 
            this.btnDashboard.Location = new System.Drawing.Point(12, 135);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(150, 50);
            this.btnDashboard.TabIndex = 4;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = true;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // btnBookings
            // 
            this.btnBookings.Location = new System.Drawing.Point(12, 359);
            this.btnBookings.Name = "btnBookings";
            this.btnBookings.Size = new System.Drawing.Size(150, 50);
            this.btnBookings.TabIndex = 1;
            this.btnBookings.Text = "Bookings";
            this.btnBookings.UseVisualStyleBackColor = true;
            this.btnBookings.Click += new System.EventHandler(this.btnBookings_Click);
            // 
            // btnTurfs
            // 
            this.btnTurfs.Location = new System.Drawing.Point(12, 191);
            this.btnTurfs.Name = "btnTurfs";
            this.btnTurfs.Size = new System.Drawing.Size(150, 50);
            this.btnTurfs.TabIndex = 0;
            this.btnTurfs.Text = "Turfs";
            this.btnTurfs.UseVisualStyleBackColor = true;
            this.btnTurfs.Click += new System.EventHandler(this.btnTurfs_Click);
            // 
            // btnCustomers
            // 
            this.btnCustomers.Location = new System.Drawing.Point(12, 303);
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.Size = new System.Drawing.Size(150, 50);
            this.btnCustomers.TabIndex = 3;
            this.btnCustomers.Text = "Customers";
            this.btnCustomers.UseVisualStyleBackColor = true;
            this.btnCustomers.Click += new System.EventHandler(this.btnCustomers_Click);
            // 
            // btnStaffs
            // 
            this.btnStaffs.Location = new System.Drawing.Point(12, 247);
            this.btnStaffs.Name = "btnStaffs";
            this.btnStaffs.Size = new System.Drawing.Size(150, 50);
            this.btnStaffs.TabIndex = 2;
            this.btnStaffs.Text = "Staffs";
            this.btnStaffs.UseVisualStyleBackColor = true;
            this.btnStaffs.Click += new System.EventHandler(this.btnStaffs_Click);
            // 
            // oOP2_databaseDataSet
            // 
            this.oOP2_databaseDataSet.DataSetName = "OOP2_databaseDataSet";
            this.oOP2_databaseDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // oOP2_databaseDataSet1
            // 
            this.oOP2_databaseDataSet1.DataSetName = "OOP2_databaseDataSet1";
            this.oOP2_databaseDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // turfBindingSource
            // 
            this.turfBindingSource.DataMember = "Turf";
            this.turfBindingSource.DataSource = this.oOP2_databaseDataSet1;
            // 
            // turfTableAdapter
            // 
            this.turfTableAdapter.ClearBeforeFill = true;
            // 
            // panel2
            // 
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 540);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(801, 10);
            this.panel2.TabIndex = 1;
            // 
            // pnlShowed
            // 
            this.pnlShowed.Controls.Add(this.panel2);
            this.pnlShowed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlShowed.Location = new System.Drawing.Point(181, 55);
            this.pnlShowed.Name = "pnlShowed";
            this.pnlShowed.Size = new System.Drawing.Size(801, 550);
            this.pnlShowed.TabIndex = 4;
            // 
            // FormAdmin
            // 
            this.ClientSize = new System.Drawing.Size(982, 605);
            this.Controls.Add(this.pnlShowed);
            this.Controls.Add(this.pnlbuttons);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Palatino Linotype", 11.89565F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaximizeBox = false;
            this.Name = "FormAdmin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TurfPRO";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FormAdmin_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlbuttons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.oOP2_databaseDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.oOP2_databaseDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.turfBindingSource)).EndInit();
            this.pnlShowed.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Button btnLogOut;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTurfpro;
        private System.Windows.Forms.Panel pnlbuttons;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnTurfs;
        private System.Windows.Forms.Button btnStaffs;
        private System.Windows.Forms.Button btnBookings;
        private OOP2_databaseDataSet oOP2_databaseDataSet;
        private OOP2_databaseDataSet1 oOP2_databaseDataSet1;
        private System.Windows.Forms.BindingSource turfBindingSource;
        private OOP2_databaseDataSet1TableAdapters.TurfTableAdapter turfTableAdapter;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel pnlShowed;
    }
}