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
    public partial class ctrl_DLAppInfo : UserControl
    {
        private int LDAppInfoID=-1;
        private clsLocalDrivingLicenseApplication _DLA;
        private clsApplication _App;
        public ctrl_DLAppInfo()
        {
            InitializeComponent();
        }

        public void LoadDLAppInfo(int LDAppInfoID)
        {
            this.LDAppInfoID = LDAppInfoID;
            LoadData();
        }

        private void LoadData()
        {
            _DLA = clsLocalDrivingLicenseApplication.Find(LDAppInfoID);
            if (_DLA == null)
            {
                MessageBox.Show("Application Not Found");
                return;
            }

            lbDLAppID.Text = LDAppInfoID.ToString();
            lbLicenseClassName.Text = clsLicenseClass.Find(_DLA.LicenseClassID).ClassName;
            lbPassedTests.Text = clsTest.GettNumberOfPassedTests(LDAppInfoID).ToString() + "/3";

            _App = clsApplication.Find((int)_DLA.ApplicationID);
            if (_App != null)
            {
                lbApplicationID.Text = _App.ApplicationID.ToString();
                LbApplicationTypeName.Text = clsApplicationTypes.Find(_App.ApplicationTypeID).ApplicationTypeTitle;
                lbStatus.Text = _App.ApplicationStatus == 1 ? "New" : _App.ApplicationStatus == 2 ? "Canceled" : "Completed";
                lbFees.Text = _App.PaidFees.ToString();
                lbApplicantPersonName.Text = clsPerson.Find(_App.ApplicantPersonID).FullName;
                lbStatusDate.Text = _App.LastStatusDate.ToShortDateString();
                lbDate.Text = _App.ApplicationDate.ToShortDateString();
                lbUserName.Text = clsUser.Find(_App.CreatedByUserID).UserName.ToString();
            }
        }    
        
        private void lbPesonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmPersonDetails frm = new frmPersonDetails(_App.ApplicantPersonID);
            frm.ShowDialog(this);
        }

        private void lblShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            clsLicense license = clsLicense.FindByApplicationID(_App.ApplicationID);
            if (license == null)
            {
                MessageBox.Show("License Not Found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmShowLicenseInfo frm = new frmShowLicenseInfo(license.LicenseID);
            frm.ShowDialog(this);
        }
    }
}
