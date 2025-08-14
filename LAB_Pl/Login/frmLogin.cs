
using System;

using System.Windows.Forms;

namespace CPMS.Login
{
    public partial class frmLogin : DevExpress.XtraEditors.XtraForm
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            lblVersion.Text = "SMART © 2025-" + DateTime.Now.Year.ToString() + " ( V." + Application.ProductVersion + ")";
        }
    }
}