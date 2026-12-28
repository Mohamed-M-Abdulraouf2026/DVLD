using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class frmLocalDrivingLicenseApplicationInfo : Form
    {
        private int LDAppInfoID = -1;
        public frmLocalDrivingLicenseApplicationInfo(int LDAppInfoID)
        {
            InitializeComponent();
            this.LDAppInfoID = LDAppInfoID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmLDLAppInfo_Load(object sender, EventArgs e)
        {
            ctrl_DLAppInfo_AppInfo1.LoadDLAppInfo(this.LDAppInfoID);
        }
    }
}
