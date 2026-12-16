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
    public partial class UC_Admin_control_Customers : UserControl
    {
        private DataAccess Da { get; set; }
        public UC_Admin_control_Customers()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            //this.PopulateGridView();
        }
        private void PopulateGridView(string sql = "select * from Customer;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvcustomer.AutoGenerateColumns = false;
            this.dgvcustomer.DataSource = ds.Tables[0];
        }

        private void txtsearchID_TextChanged(object sender, EventArgs e)
        {
            var sql = "select * from Customer where CustomerID like '%" + this.txtsearchID.Text + "%';";
            this.PopulateGridView(sql);

        }

        private void txtSearchName_TextChanged(object sender, EventArgs e)
        {
            var sql = "select * from Customer where CustomerName like '%" + this.txtSearchName.Text + "%';";
            this.PopulateGridView(sql);
        }

        private void txtSearchphone_TextChanged(object sender, EventArgs e)
        {
            var sql = "select * from Customer where Phone like '" + this.txtSearchphone.Text + "%';";
            this.PopulateGridView(sql);
        }

        private void btnShowDetails_Click(object sender, EventArgs e)
        {
            this.PopulateGridView();
        }
    }
}
