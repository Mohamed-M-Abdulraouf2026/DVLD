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
    public partial class frmIssueDriverLicenseFirstTime : Form
    {
        
        private int _LDLApplID;
        private clsLicense _License;
        private clsDriver _Driver;
        public frmIssueDriverLicenseFirstTime(int LDLAppID)
        {
            InitializeComponent();
            _LDLApplID = LDLAppID;
        }

        private void frmIssueDriverLicenseFirstTime_Load(object sender, EventArgs e)
        {
            ctrl_DLAppInfo_AppInfo1.LoadDLAppInfo(_LDLApplID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenseApplication LDLApp = clsLocalDrivingLicenseApplication.Find(_LDLApplID);
            clsApplication app = clsApplication.Find(LDLApp.ApplicationID);
            if(LDLApp==null || app==null)
            {
                MessageBox.Show("Application not found.","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }

            _License=new clsLicense();

            if(!clsDriver.PersonIsADriver(app.ApplicantPersonID))
            {
                _Driver = new clsDriver();
                _Driver.PersonID = app.ApplicantPersonID;
                _Driver.CreatedDate = DateTime.Now;
                _Driver.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                if(_Driver.Save())
                    _License.DriverID = _Driver.DriverID;
                else
                {
                    MessageBox.Show("Erorr To Save Driver Info","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                _Driver = clsDriver.FindByPersonID(app.ApplicantPersonID);
            }
    
            clsLicenseClass LicenseClass = clsLicenseClass.Find(LDLApp.LicenseClassID);
            DateTime issueDate= DateTime.Now;

            _License.DriverID = _Driver.DriverID;
            _License.ApplicationID = app.ApplicationID;
            _License.CreatedByUserID= clsGlobal.CurrentUser.UserID;
            _License.LicenseClass = LicenseClass.LicenseClassID;
            _License.IssueDate = issueDate;
            _License.ExpirationDate = issueDate.AddYears(LicenseClass.DefaultValidityLength);
            _License.Notes = string.IsNullOrWhiteSpace(tbNotes.Text) ? null : tbNotes.Text.Trim();
            _License.PaidFees = LicenseClass.ClassFees;
            _License.IsActive = true;
            _License.IssueReason = 1;

            if (_License.Save())
            {
                app.ApplicationStatus = 3;
                app.LastStatusDate = DateTime.Now;
                app.Save();
                MessageBox.Show($"License Issued Successfully With License ID = {_License.LicenseID}", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);                
            }        
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
    }
}
