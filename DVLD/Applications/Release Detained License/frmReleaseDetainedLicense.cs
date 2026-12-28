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
    public partial class frmReleaseDetainedLicense : Form
    {
        private int _LicenseID;
        private clsLicense _License;
        private clsDetainedLicense _DetainedLicense;
        private clsApplication ReleaseApp;
        private decimal AppFees = clsApplicationTypes.GetApplicationTypeFees(5);

        public frmReleaseDetainedLicense(int LicenseID)
        {
            InitializeComponent();
            _LicenseID = LicenseID;
            
            if(_LicenseID ==-1)
            {
                ctrlDriverLicenseInfoWithFilter1.LicenseFound +=
                CtrlDriverLicenseInfoWithFilter1_LicenseFound;
            }
        }

        private void CtrlDriverLicenseInfoWithFilter1_LicenseFound(object sender, EventArgs e)
        {
            _License = clsLicense.Find(ctrlDriverLicenseInfoWithFilter1.LicenseID);
            _LicenseID = _License.LicenseID;
            _DetainedLicense = clsDetainedLicense.FindByLicenseID(_LicenseID);
            bool isDetained = clsDetainedLicense.IsDetained(_LicenseID);

            if (!isDetained)
            {
                MessageBox.Show("Selected License Isn't Detained Choose Another One:"
                    , "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                btnRelease.Enabled = true;
                ctrlDriverLicenseInfoWithFilter1.DisableFilter();
                LoadDetainData();                
            }
            lbLicenseID.Text = _LicenseID.ToString();
            llbShowLicensesHistory.Enabled = true;
        }

        private void LoadDetainData()
        {
            lbDetainID.Text = _DetainedLicense.DetainID.ToString();
            lbDetainDate.Text = _DetainedLicense.DetainDate.ToShortDateString();
            decimal fineFees = _DetainedLicense.FineFees;

            lbFineFees.Text = fineFees.ToString("0");
            lbTotalFees.Text = (AppFees + fineFees).ToString("0");
            lbCreatedByUserName.Text = clsUser.Find(_DetainedLicense.CreatedByUserID).UserName.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadDefaultSettings()
        {
            llbShowNewLicensesInfo.Enabled = false;
            btnRelease.Enabled = false;
            llbShowLicensesHistory.Enabled = false;

            if (_LicenseID != -1)
            {
                _License = clsLicense.Find(_LicenseID);
                _DetainedLicense = clsDetainedLicense.FindByLicenseID(_LicenseID);
                ctrlDriverLicenseInfoWithFilter1.LoadLicenseInfoByID(_LicenseID);
                llbShowLicensesHistory.Enabled=true;
                btnRelease.Enabled = true;
                LoadDetainData();
                lbLicenseID.Text = _LicenseID.ToString();
            }
        }
        
        private void frmReleaseDetainedLicense_Load(object sender, EventArgs e)
        {
            LoadDefaultSettings();
        }

        private void llbShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseHistory frm = new frmShowLicenseHistory(clsLicense.Find(_LicenseID).ApplicationID);
            frm.ShowDialog(this);
        }

        private void llbShowNewLicensesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_LicenseID);
            frm.ShowDialog(this);
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want to Release These Detained License?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ReleaseApp =new clsApplication();
                _DetainedLicense = clsDetainedLicense.FindByLicenseID(_LicenseID);
                int PersonID = clsApplication.Find(_License.ApplicationID).ApplicantPersonID;
                ReleaseApp.ApplicantPersonID = PersonID;
                ReleaseApp.ApplicationDate = DateTime.Now;
                ReleaseApp.ApplicationTypeID = 5;
                ReleaseApp.ApplicationStatus = 3;
                ReleaseApp.LastStatusDate = DateTime.Now;
                ReleaseApp.PaidFees = AppFees;
                ReleaseApp.CreatedByUserID = clsGlobal.CurrentUser.UserID;

                if (ReleaseApp.Save())
                {
                    int ReleaseAppID = ReleaseApp.ApplicationID;
                    lbRealseAppID.Text = ReleaseAppID.ToString();

                    _DetainedLicense.IsReleased = true;
                    _DetainedLicense.ReleaseApplicationID = ReleaseAppID;
                    _DetainedLicense.ReleaseDate = DateTime.Now;
                    _DetainedLicense.ReleasedByUserID= clsGlobal.CurrentUser.UserID;

                    if (_DetainedLicense.Save())
                    {
                        MessageBox.Show(" Detained License Released Successfully ",
                        "Detained License Released", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        btnRelease.Enabled = false;
                        llbShowNewLicensesInfo.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show("Failed To Release License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Failed To Release License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }
    }
}