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
    public partial class UC_Staff_control_Customers : UserControl
    {
        private DataAccess Da { get; set; }
        public UC_Staff_control_Customers()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            //this.PopulateGridView();
            pnlInput.Resize += pnlInput_Resize;

        }
        private void pnlInput_Resize(object sender, EventArgs e)
        {
            pnlControls.Left =
                (pnlInput.ClientSize.Width - pnlControls.Width) / 2;

            pnlControls.Top = 45;
        }
        private void PopulateGridView(string sql = "select * from Customers;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvcustomers.AutoGenerateColumns = false;
            this.dgvcustomers.DataSource = ds.Tables[0];
        }


        private void lblPhn_Click(object sender, EventArgs e)
        {

        }
    }
}
