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

namespace LAB_Pl.Senders
{
    public partial class frmSenders : DevExpress.XtraEditors.XtraForm
    {
        public frmSenders()
        {
            InitializeComponent();
        }

        private void btnAddSender_Click(object sender, EventArgs e)
        {
            frmAddEditSender frm = new ();
            frm.ShowDialog();
        }
    }
}