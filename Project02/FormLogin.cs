using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project02
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            panel1.BackColor = Color.FromArgb(200, 255, 255, 255);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var sql = "select * from UserInfo where UserID = '" + this.txtUserId.Text + "' and Password = '" + this.txtPassword.Text + "';";
            SqlConnection sqlcon = new SqlConnection(@"Data Source=ABIR\SQLEXPRESS;Initial Catalog=OOP2_database;Integrated Security=True");
            sqlcon.Open();
            SqlCommand sqlcom = new SqlCommand(sql, sqlcon);
            SqlDataAdapter sda = new SqlDataAdapter(sqlcom);
            DataSet ds = new DataSet();
            sda.Fill(ds);

            if (txtUserId.Text.Trim() == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Please enter both UserID and Password.");
                return;
            }

            if (ds.Tables[0].Rows.Count == 1)
            {
                var name = ds.Tables[0].Rows[0][1].ToString();

                this.Hide();

                if (ds.Tables[0].Rows[0][3].ToString().ToString().Trim().ToLower() == "admin")
                    new FormAdmin(name, this).Show();
                else if (ds.Tables[0].Rows[0][3].ToString().ToString().Trim().ToLower().Equals("staff"))
                    new FormStaff(name, this).Show();
                else
                {
                    MessageBox.Show("Unknown user type.");
                    this.Show();
                }
            }
            else
            {
                MessageBox.Show("Invalid UserID or Password. Please Try Again.");
                this.txtUserId.Clear();
                this.txtPassword.Clear();
                this.txtUserId.Focus();
            }

            sqlcon.Close();
        }
        private void FormLogin_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                this.txtUserId.Clear();
                this.txtPassword.Clear();
                this.txtUserId.Focus();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        { 
            this.txtUserId.Clear();
            this.txtPassword.Clear();
        }

    }
}
