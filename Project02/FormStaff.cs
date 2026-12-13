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
    public partial class FormStaff : Form
    {
        public FormStaff()
        {
            InitializeComponent();
        }

        public FormLogin Fl { get; set; }
        public FormStaff(string name, FormLogin fl) : this()
        {
            this.lblUserName.Text += name;
            this.Fl = fl;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            MessageBox.Show("Logged out from System");
            this.Fl.Show();
        }

        private void FormMember_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
