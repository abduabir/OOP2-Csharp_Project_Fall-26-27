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
    public partial class UC_Staffs : UserControl
    {
        private DataAccess Da { get; set; }

        public UC_Staffs()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            //this.PopulateGridView();
            this.AutoIdGenerate();
        }
        private void PopulateGridView(string sql = "select * from UserInfo where UserType = 'staff';")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvStaff.AutoGenerateColumns = false;
            this.dgvStaff.DataSource = ds.Tables[0];
        }

        private void ClearAll()
        {
            this.txtName.Clear();
            this.txtPassword.Clear();
            this.txtPassword.ReadOnly = false;
            this.txtPhone.Clear();
            this.txtSalary.Clear();
            this.dgvStaff.ClearSelection();
            this.AutoIdGenerate();
        }
        private void AutoIdGenerate()
        {
            var sql = "select max(UserID) from UserInfo;";
            var dt = this.Da.ExecuteQueryTable(sql);
            var oldId = dt.Rows[0][0].ToString();
            var num = 0;
            if (oldId != "")
                num = Convert.ToInt32(oldId.Split('-')[1]);
            this.txtID.Text = "U-" + (++num).ToString("d3") + "-S";
        }
        private bool IsDuplicate(string column, string value)
        {
            var sql = "select * from UserInfo where " + column + " = '" + value + "' and UserID <> '" + this.txtID.Text + "';";
            var ds = this.Da.ExecuteQuery(sql);
            return ds.Tables[0].Rows.Count > 0;
        }
        private bool IsValidToSave()
        {
            if (string.IsNullOrWhiteSpace(this.txtID.Text) || string.IsNullOrWhiteSpace(this.txtName.Text) ||
                string.IsNullOrWhiteSpace(this.txtPassword.Text) || string.IsNullOrWhiteSpace(this.txtPhone.Text) ||
                string.IsNullOrWhiteSpace(this.txtSalary.Text))
            {
                MessageBox.Show("Please fill the empty fields");
                return false;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(this.txtPhone.Text.Trim(), @"^\d{11}$"))
            {
                MessageBox.Show("Phone number must be exactly 11 digits.");
                return false;
            }

            decimal salary;
            if (!decimal.TryParse(this.txtSalary.Text.Trim(), out salary) || salary <= 0)
            {
                MessageBox.Show("Please enter a valid salary (greater than 0).");
                return false;
            }

            if (this.IsDuplicate("Phone", this.txtPhone.Text.Trim()))
            {
                MessageBox.Show("This phone number is already used by another user.");
                return false;
            }

            if (this.IsDuplicate("Password", this.txtPassword.Text.Trim()))
            {
                MessageBox.Show("This password is already used. Please choose a different one.");
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var check = this.Da.ExecuteQuery("select * from UserInfo where UserID = '" + this.txtID.Text + "';");
                if (check.Tables[0].Rows.Count > 0)
                {
                    MessageBox.Show("This staff already exists. Use Update, or click Clear to add a new one.");
                    return;
                }

                if (!this.IsValidToSave())
                    return;

                var sql = @"insert into UserInfo (UserID, UserName, Password, UserType, Phone, Salary)
                        values('" + this.txtID.Text + "', '" + this.txtName.Text.Trim() + "', '" + this.txtPassword.Text.Trim() + "', 'staff', '" + this.txtPhone.Text.Trim() + "', " + this.txtSalary.Text.Trim() + ");";

                var count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("Staff added");
                else
                    MessageBox.Show("Staff hasn't been added");

                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured:\n" + exc.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                var check = this.Da.ExecuteQuery("select * from UserInfo where UserID = '" + this.txtID.Text + "' and UserType = 'staff';");
                if (check.Tables[0].Rows.Count != 1)
                {
                    MessageBox.Show("Please double-click a staff in the list first, then change the details.");
                    return;
                }

                if (!this.IsValidToSave())
                    return;

                var sql = @"update UserInfo
                         set UserName = '" + this.txtName.Text.Trim() + @"',
                         Phone = '" + this.txtPhone.Text.Trim() + @"',
                         Salary = " + this.txtSalary.Text.Trim() + @"
                         where UserID = '" + this.txtID.Text + "' and UserType = 'staff';";

                var count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("Staff updated");
                else
                    MessageBox.Show("Staff hasn't been updated");

                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured:\n" + exc.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvStaff.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Please select a row first to remove.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                var id = this.dgvStaff.CurrentRow.Cells[0].Value.ToString();
                var name = this.dgvStaff.CurrentRow.Cells[1].Value.ToString();

                DialogResult result = MessageBox.Show($"Are you sure to remove {name}?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                    return;

                var sql = "delete from UserInfo where UserID = '" + id + "' and UserType = 'staff';";
                int count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show(name.ToUpper() + " has been removed from list");
                else
                    MessageBox.Show("Staff hasn't been removed");

                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception exc)
            {
                if (exc.Message.Contains("REFERENCE constraint"))
                    MessageBox.Show("This staff cannot be removed because bookings are linked to them.");
                else
                    MessageBox.Show("An error has occured:\n" + exc.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.ClearAll();
        }

        private void dgvStaff_DoubleClick(object sender, EventArgs e)
        {
            if (this.dgvStaff.CurrentRow == null) return;

            this.txtID.Text = this.dgvStaff.CurrentRow.Cells[0].Value.ToString();
            this.txtName.Text = this.dgvStaff.CurrentRow.Cells[1].Value.ToString();
            this.txtPhone.Text = this.dgvStaff.CurrentRow.Cells[2].Value.ToString();
            this.txtSalary.Text = this.dgvStaff.CurrentRow.Cells[3].Value.ToString();
            this.txtPassword.ReadOnly = true;
        }
        private void txtSearchName_TextChanged(object sender, EventArgs e)
        {
            var sql = "select * from UserInfo where UserType = 'staff' and UserName like '%" + this.txtSearchName.Text + "%';";
            this.PopulateGridView(sql);
        }

        private void txtSearchPhone_TextChanged(object sender, EventArgs e)
        {
            var sql = "select * from UserInfo where UserType = 'staff' and Phone like '" + this.txtSearchPhone.Text + "%';";
            this.PopulateGridView(sql);
        }

        private void btnShowDetails_Click(object sender, EventArgs e)
        {
            this.PopulateGridView();
        }
    }
}
