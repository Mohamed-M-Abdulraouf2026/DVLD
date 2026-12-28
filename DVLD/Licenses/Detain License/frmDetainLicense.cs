using DVLD_Business;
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
    public partial class frmDetainLicense : Form
    {
        private clsLicense _License;
        private int _LicenseID = -1;
        private clsDetainedLicense _DetainedLicense;
        
        public frmDetainLicense(int ID)
        {
            InitializeComponent();
            _LicenseID = ID;
        }
        
        public frmDetainLicense()
        {
            InitializeComponent();
            ctrlDriverLicenseInfoWithFilter1.LicenseFound +=
                CtrlDriverLicenseInfoWithFilter1_LicenseFound;
        }

        private void CtrlDriverLicenseInfoWithFilter1_LicenseFound(object sender, EventArgs e)
        {
            _License = clsLicense.Find(ctrlDriverLicenseInfoWithFilter1.LicenseID);
            _LicenseID=_License.LicenseID;
            bool isDetained = clsDetainedLicense.IsDetained(_LicenseID);

            if (isDetained)
            {
                MessageBox.Show("Selected License is Already Detained Choose Another One:"
                    , "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                btnDetain.Enabled = true;
            }
            lbLicenseID.Text = _LicenseID.ToString();
            ctrlDriverLicenseInfoWithFilter1.DisableFilter();
            llbShowLicensesHistory.Enabled = true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadDefaultSettings()
        {            
            lbDetainDate.Text = DateTime.Now.ToString("yyyy/MM/dd");                       
            lbCreatedByUserName.Text = clsGlobal.CurrentUser.UserName;
            
            bool DisabledSearch = _LicenseID != -1 ? true : false;

            btnDetain.Enabled = DisabledSearch;
            tbFineFees.Enabled = DisabledSearch;
            llbShowNewLicensesInfo.Enabled = DisabledSearch;
            llbShowLicensesHistory.Enabled = DisabledSearch;
            lbLicenseID.Text = DisabledSearch ? _LicenseID.ToString() : lbLicenseID.Text;
            
            if (DisabledSearch)
                ctrlDriverLicenseInfoWithFilter1.DisableFilter();
        }

        private void frmDetainLicense_Load(object sender, EventArgs e)
        {
            LoadDefaultSettings();
        }

        private void llbShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseHistory frm = new frmShowLicenseHistory(_License.ApplicationID);
            frm.ShowDialog(this);
        }

        private void llbShowNewLicensesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_License.LicenseID);
            frm.ShowDialog(this);
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want to Detain These License?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int PersonID = clsApplication.Find(_License.ApplicationID).ApplicantPersonID;

                _DetainedLicense = new clsDetainedLicense();
                _DetainedLicense.LicenseID = _LicenseID;
                _DetainedLicense.DetainDate = DateTime.Now;
                _DetainedLicense.FineFees = decimal.TryParse(tbFineFees.Text, out decimal result) ? result : -1;
                _DetainedLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                _DetainedLicense.IsReleased = false;

                if (_DetainedLicense.Save())
                {
                    lbDetainID.Text = _DetainedLicense.DetainID.ToString();

                    MessageBox.Show($"License Detained Successfully With ID={_DetainedLicense.DetainID}",
                        "License Detained", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    btnDetain.Enabled = false;
                    llbShowNewLicensesInfo.Enabled = true;
                }
                else
                {
                    MessageBox.Show("Failed To Detain License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        private void tbFineFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbFineFees.Text))
            {
                e.Cancel = true;
                tbFineFees.Focus();
                errorProvider1.SetError(tbFineFees, "Fine Fees Should have a Value");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbFineFees, "");
            }
        }
    }
}
