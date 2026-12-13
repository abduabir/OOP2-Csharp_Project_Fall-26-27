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
        }
        public FormAdmin(string name, FormLogin fl) : this()
        {
            this.lblUserName.Text += name;
            this.Fl = fl;
        }
        private void btnLogOut_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            MessageBox.Show("Logged out from System");
            this.Fl.Show();

        }
        private void FormAdmin_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
        
    }
}
