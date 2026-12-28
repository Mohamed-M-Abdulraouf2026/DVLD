using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class ctrlDriverLicenseInfo : UserControl
    {
        private clsApplication _app;
        private clsLicense _License;
        public int PersonID { get; set; }
        public ctrlDriverLicenseInfo()
        {
            InitializeComponent();
        }

        public void LoadLicenseInfoByLDLAppID(int LDLAppID)
        {         
            clsLocalDrivingLicenseApplication _LDLApp = clsLocalDrivingLicenseApplication.Find(LDLAppID);
            _app = clsApplication.Find(_LDLApp.ApplicationID);
            if (_app == null)
            {
                MessageBox.Show("Application Not Found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            LoadData();
        }
        
        public bool LoadLicenseInfoByLicenseID(int LicenseID)
        {
            _License = clsLicense.Find(LicenseID);

            if (_License == null)
            {
                MessageBox.Show("License Not Found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }            
            _app = clsApplication.Find(_License.ApplicationID);
            LoadData();
            return true;
        }

        private string GetIssueReason(byte issueReason)
        {            
            switch (issueReason)
            {
                case 1:
                    return "First Time";
                case 2:
                    return "Renew";
                case 3:
                    return "Replacement for Damaged";
                case 4:
                    return "Replacement for Lost";
            }
            return "UnKnown";
        }
       
        private void LoadData()
        {
            clsPerson person = clsPerson.Find(_app.ApplicantPersonID);
            clsDriver driver = clsDriver.FindByPersonID(person.ID);
            PersonID = person.ID;
            _License = clsLicense.FindByApplicationID(_app.ApplicationID);
            lbClassName.Text = clsLicenseClass.Find(_License.LicenseClass).ClassName;
            lbFullName.Text = person.FullName;
            lbLicenseID.Text = _License.LicenseID.ToString();
            lbNationalNo.Text = person.NationalNo;
            lbGender.Text = person.Gendor == 0 ? "Male" : "Female";
            lbIssueDate.Text = _License.IssueDate.ToString("yyyy-MM-dd");
            lbIssueReason.Text = GetIssueReason(_License.IssueReason);
            lbNotes.Text = string.IsNullOrWhiteSpace(_License.Notes) ? "No Notes" : _License.Notes;
            lbIsActive.Text = _License.IsActive == true ? "Yes" : "No";
            lbDateOfBirth.Text = person.DateOfBirth.ToString("yyyy-MM-dd");
            lbDriverID.Text = driver.DriverID.ToString();
            lbExpirationDate.Text = _License.ExpirationDate.ToString("yyyy-MM-dd");
            lbIsDetained.Text = clsDetainedLicense.IsDetained(_License.LicenseID) == true ? "Yes" : "No";
            //pbPersonImg

            if (!string.IsNullOrWhiteSpace(person.ImagePath) && File.Exists(person.ImagePath))
            {
                pbPersonImg.Load(person.ImagePath);

            }
            else
            {
                pbPersonImg.Image = person.Gendor == 0 ? Properties.Resources.Male_512 :
                    Properties.Resources.Female_512;
            }

        }
    }
}
