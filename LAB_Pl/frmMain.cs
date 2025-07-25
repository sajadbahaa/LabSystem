using DevExpress.XtraEditors;
using LAB_Pl.Appointments;
using LAB_Pl.Devices;
using LAB_Pl.Doctors;
using LAB_Pl.Notes;
using LAB_Pl.Senders;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAB_Pl
{
    public partial class frmMain : DevExpress.XtraEditors.XtraForm
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnAnalysis_Click(object sender, EventArgs e)
        {
            frmAnalysis frm = new frmAnalysis();
            frm.ShowDialog();
        }

        private void btnAppointments_Click(object sender, EventArgs e)
        {
            frmAppointments frm = new frmAppointments();
            frm.ShowDialog();
        }

        private void btnDcoctors_Click(object sender, EventArgs e)
        {
            frmDoctors frm = new frmDoctors();
            frm.ShowDialog();
        }

        private void btnDevices_Click(object sender, EventArgs e)
        {
            frmDevces frm = new frmDevces();
            frm.ShowDialog();
        }

        private void btnNotes_Click(object sender, EventArgs e)
        {
            frmNotes frm = new frmNotes();
            frm.ShowDialog();
        }

        private void btnSenders_Click(object sender, EventArgs e)
        {
            frmSenders frm = new frmSenders();
            frm.ShowDialog();
        }
    }
}