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
    public partial class frmShowLicenseInfo : Form
    {
        private int ID;
        private bool _LDLAppEnabled;

        public frmShowLicenseInfo(int ID,bool LDLAppEnabled=false)
        {
            InitializeComponent();
            this.ID= ID;
            _LDLAppEnabled = LDLAppEnabled;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmShowLicenseInfo_Load(object sender, EventArgs e)
        {
            if (_LDLAppEnabled)
            {
                ctrlDriverLicenseInfo1.LoadLicenseInfoByLDLAppID(ID);
            }
            else
            {
                ctrlDriverLicenseInfo1.LoadLicenseInfoByLicenseID(ID);
            }
        }
    }
}
