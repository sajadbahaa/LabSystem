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

namespace LAB_Pl.Patients
{
    public partial class frmPatients : DevExpress.XtraEditors.XtraForm
    {
        public frmPatients()
        {
            InitializeComponent();
        }

        private void btnAddPatient_Click(object sender, EventArgs e)
        {
            frmAddEditPatient frm = new ();
            frm.ShowDialog();
        }
    }
}