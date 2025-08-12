using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;

namespace LAB_Pl.Devices;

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

    private void frmDevces_Load(object sender, EventArgs e)
    {

    }
}