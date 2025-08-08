using DevExpress.XtraEditors;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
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














        private async void btnLogin_Click(object sender, EventArgs e)
        {





        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            lblVersion.Text = "SMART © 2025-" + DateTime.Now.Year.ToString() + " ( V." + Application.ProductVersion + ")";
        }
    }
}