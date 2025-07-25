using DevExpress.XtraEditors;
using LAB_Pl.Analysis;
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
    public partial class frmAnalysis : DevExpress.XtraEditors.XtraForm
    {
        public frmAnalysis()
        {
            InitializeComponent();
        }

        private void btnAddAnalysis_Click(object sender, EventArgs e)
        {
            frmAddEditAnalysis frmAnalysis = new frmAddEditAnalysis();
            frmAnalysis.ShowDialog();
        }


    }
}