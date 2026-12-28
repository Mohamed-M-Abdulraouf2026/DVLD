using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class ctrlDriver_InternationalLincense_Info : UserControl
    {
        private clsInternationalLicense _InternationalLicense;
        
        public ctrlDriver_InternationalLincense_Info()
        {
            InitializeComponent();
        }
        
        public void LoadInternationalLicenseInfoByID(int InternationalLicenseID)
        {
            _InternationalLicense = clsInternationalLicense.Find(InternationalLicenseID);
            
            if (_InternationalLicense == null)
            {
                MessageBox.Show("International License Not Found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadData();
        }

        private void LoadData()
        {
            int AppID = _InternationalLicense.ApplicationID;
            clsPerson person = clsPerson.Find(clsApplication.Find(AppID).ApplicantPersonID);
            clsDriver driver = clsDriver.FindByPersonID(person.ID);

            lbFullName.Text = person.FullName;
            lbInternationalLicenseID.Text = _InternationalLicense.InternationalLicenseID.ToString();
            lbLicenseID.Text = _InternationalLicense.IssuedUsingLocalLicenseID.ToString();
            lbNationalNo.Text = person.NationalNo;
            lbGender.Text = person.Gendor == 0 ? "Male" : "Female";
            lbIssueDate.Text = _InternationalLicense.IssueDate.ToString("yyyy-MM-dd");
            lbApplicationID.Text = AppID.ToString();
            lbIsActive.Text = _InternationalLicense.IsActive == true ? "Yes" : "No";
            lbDateOfBirth.Text = person.DateOfBirth.ToString("yyyy-MM-dd");
            lbDriverID.Text = driver.DriverID.ToString();
            lbExpirationDate.Text = _InternationalLicense.ExpirationDate.ToString("yyyy-MM-dd");

            if (!string.IsNullOrWhiteSpace(person.ImagePath) && File.Exists(person.ImagePath))
                pbPersonImg.Load(person.ImagePath);
            else
                pbPersonImg.Image = person.Gendor == 0 ? Properties.Resources.Male_512 :
                    Properties.Resources.Female_512;
        }

    }
}
