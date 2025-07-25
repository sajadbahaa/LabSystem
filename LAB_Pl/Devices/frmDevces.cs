using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAB_Pl.Devices
{
    public partial class frmDevces : DevExpress.XtraEditors.XtraForm
    {
        public frmDevces()
        {
            InitializeComponent();
        }

        private void btnAddDevice_Click(object sender, EventArgs e)
        {
            frmAddEditDevice frm = new frmAddEditDevice();
            frm.ShowDialog();
        }
    }
}