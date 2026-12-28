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
    public partial class frmNewInternationalLicenseApplications : Form
    {
        private clsInternationalLicense InternationalLicense;
        private clsApplication App;    
        private int LocalLicenseID;
        private int PersonID;
        
        public frmNewInternationalLicenseApplications()
        {
            InitializeComponent();
            ctrlDriverLicenseInfoWithFilter1.LicenseFound +=
                CtrlDriverLicenseInfoWithFilter1_LicenseFound;
        }

        private void CtrlDriverLicenseInfoWithFilter1_LicenseFound(object sender, EventArgs e)
        {         
            LocalLicenseID = ctrlDriverLicenseInfoWithFilter1.LicenseID;
            lbLocalLicenseID.Text = LocalLicenseID.ToString();                        
            llbShowLicensesHistory.Enabled = true;

            if (clsLicense.Find(LocalLicenseID).LicenseClass != 3)
            {
                MessageBox.Show("Selected License should be Class 3, select another one.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //
            btnIssue.Enabled = true;
            PersonID = ctrlDriverLicenseInfoWithFilter1.PersonID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llbShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            int AppID = clsLicense.Find(LocalLicenseID).ApplicationID;
            frmShowLicenseHistory frm = new frmShowLicenseHistory(AppID);
            frm.ShowDialog(this);
        }

        private void llbShowLicensesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frm_InternationalLicense_Info frm = new frm_InternationalLicense_Info(InternationalLicense.InternationalLicenseID);
            frm.ShowDialog(this);
        }

        private void LoadDefualSettings()
        {
            lbAppDate.Text = DateTime.Now.ToShortDateString();
            lbIssueDate.Text = DateTime.Now.ToShortDateString();
            lbFees.Text = clsApplicationTypes.GetApplicationTypeFees(6).ToString();
            
            lbExpirationDate.Text = (DateTime.Now.AddYears(1)).ToShortDateString();
            lbCreatedByUserID.Text=clsGlobal.CurrentUser.UserID.ToString();
            btnIssue.Enabled = false;
            llbShowLicensesHistory.Enabled = false;
            llbShowLicensesInfo.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.IntLicenseRealse = true;
        }

        private void frmNew_InternationalLicense_App_Load(object sender, EventArgs e)
        {
            LoadDefualSettings();

            if (ctrlDriverLicenseInfoWithFilter1.IsFound)
            {
                LocalLicenseID = ctrlDriverLicenseInfoWithFilter1.LicenseID;
                lbLocalLicenseID.Text = LocalLicenseID.ToString();
                llbShowLicensesHistory.Enabled = true;
            }
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want To Issue The License","Confirm",
                MessageBoxButtons.YesNo,MessageBoxIcon.Question)== DialogResult.Yes)
            {
                //MessageBox.Show();
                int AppTypeID = 6;
                int CurrentUserID = clsGlobal.CurrentUser.UserID;
                DateTime CurrentTime= DateTime.Now;
                App = new clsApplication();
                App.ApplicantPersonID = PersonID;
                App.ApplicationDate= CurrentTime;
                App.LastStatusDate = CurrentTime;
                App.ApplicationTypeID = AppTypeID;
                App.ApplicationStatus = 3;
                App.PaidFees = clsApplicationTypes.GetApplicationTypeFees(AppTypeID);
                App.CreatedByUserID = CurrentUserID;
                if(App.Save())
                {
                    InternationalLicense = new clsInternationalLicense();
                    InternationalLicense.ApplicationID = App.ApplicationID;
                    InternationalLicense.DriverID = clsDriver.FindByPersonID(PersonID).DriverID;
                    InternationalLicense.IssuedUsingLocalLicenseID = LocalLicenseID;
                    InternationalLicense.IssueDate = CurrentTime;
                    InternationalLicense.IsActive = true;
                    InternationalLicense.CreatedByUserID = CurrentUserID;
                    InternationalLicense.ExpirationDate = CurrentTime.AddYears(1);
                    if(InternationalLicense.Save())
                    {
                        MessageBox.Show($"International License Issued Successfully With ID ={InternationalLicense.InternationalLicenseID}",
                            "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        lb_ILLicenseID.Text= InternationalLicense.InternationalLicenseID.ToString();
                        lb_ILAppID.Text=App.ApplicationID.ToString();
                        ctrlDriverLicenseInfoWithFilter1.DisableFilter();
                        llbShowLicensesInfo.Enabled = true;
                        btnIssue.Enabled = false;
                    }
                    else
                    {
                        MessageBox.Show("Failed To Creat International License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("No Application Created For This License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }
    }
}
