using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project02
{
    public partial class FormAdmin : Form
    {
        public FormLogin Fl { get; set; }
        public FormAdmin()
        {
            InitializeComponent();
            LoadPage(new UC_Dashboard());
        }
        public FormAdmin(string name, FormLogin fl) : this()
        {
            this.lblUserName.Text += name;
            this.Fl = fl;
        }
        private bool isLoggingOut = false;
        private void btnLogOut_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Do you want to log out?",
        "Confirm Logout",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                isLoggingOut = true;
                this.Fl.Show();
                this.Close();
            }
        }
        private void FormAdmin_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!isLoggingOut)
            {
                Application.Exit();
            }
        }

        private void pnlInput_Paint(object sender, PaintEventArgs e)
        {

        }
        private void lblUserName_Click(object sender, EventArgs e)
        {

        }
        private void LoadPage(UserControl page)
        {
            pnlShowed.Controls.Clear();

            page.Dock = DockStyle.Fill;

            pnlShowed.Controls.Add(page);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            LoadPage(new UC_Dashboard());
        }

        private void btnTurfs_Click(object sender, EventArgs e)
        {
            LoadPage(new UC_Turfs());
        }

        private void btnStaffs_Click(object sender, EventArgs e)
        {
            LoadPage(new UC_Staffs());
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            LoadPage(new UC_Admin_control_Customers());
        }

        private void btnBookings_Click(object sender, EventArgs e)
        {
            LoadPage(new UC_Admin_control_Bookings());
        }
    }
}
