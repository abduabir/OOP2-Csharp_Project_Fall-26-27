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
    public partial class UC_Turfs : UserControl
    {
        private DataAccess Da { get; set; }
        public UC_Turfs()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.LoadComboFromDb(this.cmbTurftype, "TurfType");
            this.LoadComboFromDb(this.cmbStatus, "Status");
            //this.PopulateGridView();
            this.AutoIdGenerate();
            pnlInput.Resize += pnlInput_Resize;
        }
        private void pnlInput_Resize(object sender, EventArgs e)
        {
            pnlFormContent.Left =
                (pnlInput.ClientSize.Width - pnlFormContent.Width) / 2;

            pnlFormContent.Top = 45;
        }
        private void PopulateGridView(string sql = "select * from Turfs;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvTurf.AutoGenerateColumns = false;
            this.dgvTurf.DataSource = ds.Tables[0];
        }
        private void ClearAll()
        {
            this.txtID.Clear();
            this.txtTurfName.Clear();
            this.txthourlyrate.Clear();
            this.cmbTurftype.SelectedIndex = -1;
            this.cmbStatus.SelectedIndex = -1;
            this.cmbTurftype.Text = "";
            this.cmbStatus.Text = "";
            this.dgvTurf.ClearSelection();
            this.AutoIdGenerate();
        }
        private void AutoIdGenerate()
        {
            var sql = "select max(turfid) from Turfs;";
            var dt = this.Da.ExecuteQueryTable(sql);
            var oldId = dt.Rows[0][0].ToString();
            var num = 0;
            if (oldId != "")
                num = Convert.ToInt32(oldId.Split('-')[1]);
            var recentId = "T-" + (++num).ToString("d3");
            this.txtID.Text = recentId;
        }
        private bool IsValidToSave()
        {
            if (string.IsNullOrEmpty(this.txtID.Text) || string.IsNullOrEmpty(this.txtTurfName.Text) ||
                string.IsNullOrEmpty(this.txthourlyrate.Text) || string.IsNullOrEmpty(this.cmbStatus.Text) ||
                string.IsNullOrEmpty(this.cmbTurftype.Text))
                return false;
            else
                return true;
        }
        private bool askingConfirm = false;

        private void ConfirmNewItem(ComboBox cmb, string label)
        {
            if (askingConfirm) return;

            string text = cmb.Text.Trim();
            if (text == "") return;

            foreach (var item in cmb.Items)
            {
                if (string.Equals(item.ToString(), text, StringComparison.OrdinalIgnoreCase))
                {
                    cmb.Text = item.ToString();
                    return;
                }
            }

            askingConfirm = true;
            try
            {
                DialogResult result = MessageBox.Show(
                    "\"" + text + "\" is not in the list.\nDo you want to add it as a new " + label + "?",
                    "Add New " + label,
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    cmb.Items.Add(text);
                    cmb.Text = text;
                }
                else
                    cmb.Text = "";
            }
            finally
            {
                askingConfirm = false;
            }
        }
        private void txthourlyrate_TextChanged(object sender, EventArgs e)
        {
            decimal number;
            bool valid = decimal.TryParse(this.txthourlyrate.Text, out number) && number > 0;
            this.lblhourlyrate.Visible = this.txthourlyrate.Text != "" && !valid;
        }

        private void cmbTurftype_Leave(object sender, EventArgs e)
        {
            ConfirmNewItem(this.cmbTurftype, "turf type");
        }

        private void cmbStatus_Leave(object sender, EventArgs e)
        {
            ConfirmNewItem(this.cmbStatus, "status");
        }
        private void LoadComboFromDb(ComboBox cmb, string column)
        {
            var dt = this.Da.ExecuteQueryTable("select distinct " + column + " from Turfs;");
            foreach (DataRow row in dt.Rows)
            {
                string value = row[0].ToString();
                if (value != "" && !cmb.Items.Contains(value))
                    cmb.Items.Add(value);
            }
        }
        private void pnlFormContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToSave())
                {
                    MessageBox.Show("Please fill the empty fields");
                    return;
                }

                var query = "select * from Turfs where TurfId = '" + this.txtID.Text + "';";
                var ds = this.Da.ExecuteQuery(query);

                if (ds.Tables[0].Rows.Count == 1)
                {
                    //update
                    var sql = @"update Turfs
                                set TurfName = '" + this.txtTurfName.Text + @"',
                                HourlyRate = " + this.txthourlyrate.Text + @",
                                Turftype = '" + this.cmbTurftype.Text + @"',
                                Status = '" + this.cmbStatus.Text + @"'
                                where TurfId = '" + this.txtID.Text + "';";

                    var count = this.Da.ExecuteDMLQuery(sql);

                    if (count == 1)
                        MessageBox.Show("Data updated");
                    else
                        MessageBox.Show("Data hasn't been updated");
                }
                else
                {
                    //insert
                    var sql = @"insert into Turfs (TurfID, TurfName, HourlyRate, TurfType, Status) values('" + this.txtID.Text + "', '" + this.txtTurfName.Text + "', " + this.txthourlyrate.Text + ", '" + this.cmbTurftype.Text + "', '" + this.cmbStatus.Text + "');";
                    var count = this.Da.ExecuteDMLQuery(sql);

                    if (count == 1)
                        MessageBox.Show("Data Added");
                    else
                        MessageBox.Show("Data hasn't been added");
                }

                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured:\n" + exc.Message);
            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.ClearAll();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvTurf.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Please select a row first to remove.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                var id = this.dgvTurf.CurrentRow.Cells[0].Value.ToString();
                var name = this.dgvTurf.CurrentRow.Cells[1].Value.ToString();

                DialogResult result = MessageBox.Show($"Are you sure to remove {name}?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                    return;

                var sql = "delete from Turfs where TurfId = '" + id + "';";
                int count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show(name.ToUpper() + " has been removed from list");
                else
                    MessageBox.Show("Data hasn't been removed");

                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured:\n" + exc.Message);
            }

        }
        private void dgvTurf_DoubleClick(object sender, EventArgs e)
        {
            this.txtID.Text = this.dgvTurf.CurrentRow.Cells[0].Value.ToString();
            this.txtTurfName.Text = this.dgvTurf.CurrentRow.Cells[1].Value.ToString();
            this.txthourlyrate.Text = this.dgvTurf.CurrentRow.Cells[3].Value.ToString();
            this.cmbTurftype.Text = this.dgvTurf.CurrentRow.Cells[2].Value.ToString();
            this.cmbStatus.Text = this.dgvTurf.CurrentRow.Cells[4].Value.ToString();
        }

        private void txtSearchName_TextChanged(object sender, EventArgs e)
        {
            var sql = "select * from Turfs where turfname like '" + this.txtSearchName.Text + "%';";
            this.PopulateGridView(sql);
        }

        private void txtSearchType_TextChanged(object sender, EventArgs e)
        {
            var sql = "select * from Turfs where turftype like '%" + this.txtSearchType.Text + "%';";
            this.PopulateGridView(sql);

        }

        private void btnShowDetails_Click(object sender, EventArgs e)
        {
            this.PopulateGridView();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToSave())
                {
                    MessageBox.Show("Please double-click a turf in the list first, then change its details.");
                    return;
                }

                var query = "select * from Turfs where TurfId = '" + this.txtID.Text + "';";
                var ds = this.Da.ExecuteQuery(query);

                if (ds.Tables[0].Rows.Count != 1)
                {
                    MessageBox.Show("Please double-click a turf in the list first, then change its details.");
                    this.ClearAll();
                    return;
                }

                var sql = @"update Turfs
                    set TurfName = '" + this.txtTurfName.Text + @"',
                    HourlyRate = " + this.txthourlyrate.Text + @",
                    Turftype = '" + this.cmbTurftype.Text + @"',
                    Status = '" + this.cmbStatus.Text + @"'
                    where TurfId = '" + this.txtID.Text + "';";

                var count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("Data updated");
                else
                    MessageBox.Show("Data hasn't been updated");

                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured:\n" + exc.Message);
            }
        }
    }
}
