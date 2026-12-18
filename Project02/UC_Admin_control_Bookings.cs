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
    public partial class UC_Admin_control_Bookings: UserControl
    {
        private DataAccess Da { get; set; }
        public UC_Admin_control_Bookings()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            //this.PopulateGridView();

        }
        private void PopulateGridView(string sql = "select * from Booking;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvBookings.AutoGenerateColumns = false;
            this.dgvBookings.DataSource = ds.Tables[0];
        }

        private void txtsearchID_TextChanged(object sender, EventArgs e)
        {
            var sql = "select * from Booking where BookingID like '%" + this.txtsearchID.Text + "%';";
            this.PopulateGridView(sql);

        }

        private void txtSearchName_TextChanged(object sender, EventArgs e)
        {
            var sql = "select b.* from Booking b inner join Customer c on b.CustomerID = c.CustomerID where c.CustomerName like '%" + this.txtSearchName.Text + "%';";
            this.PopulateGridView(sql);
        }

        private void txtSearchphone_TextChanged(object sender, EventArgs e)
        {
            var sql = "select b.* from Booking b inner join Customer c on b.CustomerID = c.CustomerID where c.Phone like '" + this.txtSearchphone.Text + "%';";
            this.PopulateGridView(sql); 

        }

        private void btnShowDetails_Click(object sender, EventArgs e)
        {
            this.PopulateGridView();
        }

        private void txtSearchDate_TextChanged(object sender, EventArgs e)
        {
            var sql = "select * from Booking where convert(varchar(10), BookingDate, 23) like '%" + this.txtSearchDate.Text + "%';";
            this.PopulateGridView(sql); 
        }
    }
}
