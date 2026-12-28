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
    public partial class ctrlDriverLicenseInfoWithFilter : UserControl
    {
        public int LicenseID;
        public bool IsFound;
        public int PersonID;
        public bool IntLicenseRealse = false;
        public event EventHandler LicenseFound;

        public ctrlDriverLicenseInfoWithFilter()
        {
            InitializeComponent();
        }

        private void btnFindLicense_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbLicenseID.Text))
            { MessageBox.Show("Please Enter Licnese ID", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
         
            if (int.TryParse(tbLicenseID.Text.Trim(), out int result))
            {
                LicenseID = result;
            }
            else
            {
                MessageBox.Show("Invalid License ID", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (clsLicense.Find(LicenseID)==null)
            {
                MessageBox.Show("License Not Found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if(IntLicenseRealse)
            {

                int internationalLicenseID = clsInternationalLicense.GetValidInternationalLicenseID(clsLicense.Find(LicenseID).DriverID);
            
                if (internationalLicenseID != -1)
                {
                    MessageBox.Show($"Person Already Have an Active International License With ID ={internationalLicenseID}",
                        "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if (ctrlDriverLicenseInfo1.LoadLicenseInfoByLicenseID(LicenseID))
            {
                IsFound = true;
                PersonID = ctrlDriverLicenseInfo1.PersonID;
                LicenseFound?.Invoke(this, EventArgs.Empty);
            }

        }
                
        public void DisableFilter()
        {
            gbFilters.Enabled = false;            
        }

        public void LoadLicenseInfoByID(int ID)
        {
            if (clsLicense.Find(ID) == null)
            {
                MessageBox.Show("License Not Found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ctrlDriverLicenseInfo1.LoadLicenseInfoByLicenseID(ID);
            tbLicenseID.Text = ID.ToString();           
            gbFilters.Enabled = false;
        }
    }
}
