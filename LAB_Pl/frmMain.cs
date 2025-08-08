using LAB_Pl.Appointments;
using LAB_Pl.Categories;
using LAB_Pl.Devices;
using LAB_Pl.Doctors;
using LAB_Pl.Notes;
using LAB_Pl.Patients;
using LAB_Pl.Reports;
using LAB_Pl.Senders;
using LAB_Pl.Settings;
using LAB_Pl.Users;
using System;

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

        private void btnPatientList_Click(object sender, EventArgs e)
        {
            frmPatients frm = new frmPatients();
            frm.ShowDialog();
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            frmCategories frm = new frmCategories();
            frm.ShowDialog();
        }

        private void btnDeviceAndAnalysis_Click(object sender, EventArgs e)
        {

        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            frmSettings  frmSettings = new frmSettings();
            frmSettings.ShowDialog();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            frmUsers frmUsers = new frmUsers();
            frmUsers.ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            frmReports frm = new frmReports();
            frm.ShowDialog();

        }
    }
}