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

namespace LAB_Pl.Notes
{
    public partial class frmNotes : DevExpress.XtraEditors.XtraForm
    {
        public frmNotes()
        {
            InitializeComponent();
        }

        private void btnAddNote_Click(object sender, EventArgs e)
        {
            frmAddEditNote frm = new();
            frm.ShowDialog();
        }
    }
}