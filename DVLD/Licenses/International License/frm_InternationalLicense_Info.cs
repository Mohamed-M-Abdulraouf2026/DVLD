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
    public partial class frm_InternationalLicense_Info : Form
    {
        private int _InternationalLicenseID;
        public frm_InternationalLicense_Info(int InternationalLicenseID)
        {
            InitializeComponent();
            _InternationalLicenseID = InternationalLicenseID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frm_InternationalLicense_Info_Load(object sender, EventArgs e)
        {
            ctrlDriver_InternationalLincense_Info1.LoadInternationalLicenseInfoByID(_InternationalLicenseID);
        }
    }
}
