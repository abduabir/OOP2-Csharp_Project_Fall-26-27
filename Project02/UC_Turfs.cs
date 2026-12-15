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

        private void pnlFormContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
