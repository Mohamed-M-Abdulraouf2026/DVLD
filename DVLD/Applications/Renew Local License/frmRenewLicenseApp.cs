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
    public partial class frmRenewLicenseApp : Form
    {
        private int ApplicationTypeID = 2;
        private clsLicense oldLicense;
        private clsLicense NewLicense;
        private int NewLicenseID;
        private clsApplication RenewApp;
        private clsLicenseClass licenseClass;
        private decimal AppFees = clsApplicationTypes.GetApplicationTypeFees(2);
        
        public frmRenewLicenseApp()
        {
            InitializeComponent();
            ctrlDriverLicenseInfoWithFilter1.LicenseFound +=
                CtrlDriverLicenseInfoWithFilter1_LicenseFound;
        }

        private void CtrlDriverLicenseInfoWithFilter1_LicenseFound(object sender, EventArgs e)
        {
            oldLicense = clsLicense.Find(ctrlDriverLicenseInfoWithFilter1.LicenseID);
            
            DateTime ExpirationDate = oldLicense.ExpirationDate;

            if (ExpirationDate > DateTime.Now)
            {
                MessageBox.Show("Selected License is not Yet Expired,It Will Expire On:" +
                    $"{ExpirationDate.ToShortDateString()} ", "Not Allowed", MessageBoxButtons.OK, 
                    MessageBoxIcon.Error);                                
            }
            else
            {
                btnRenew.Enabled = true;
            }
            licenseClass = clsLicenseClass.Find(oldLicense.LicenseClass);
            ctrlDriverLicenseInfoWithFilter1.DisableFilter();
            llbShowLicensesHistory.Enabled = true;
            lbOldLicenseID.Text = oldLicense.LicenseID.ToString();
            lbExpirationDate.Text = ExpirationDate.ToString();
            decimal LicenseFees = licenseClass.ClassFees;
            lbLicenseFees.Text=LicenseFees.ToString();
            lbExpirationDate.Text = DateTime.Now.AddYears((int)licenseClass.DefaultValidityLength).ToShortDateString();
            lbTotalFees.Text = (LicenseFees + AppFees).ToString("0");            
        }

        private void LoadDefaultSettings()
        {
            string currentDate = DateTime.Now.ToString("yyyy/MM/dd");
            lbAppDate.Text = currentDate;
            lbIssueDate.Text = currentDate;
            lbFees.Text = AppFees.ToString();
            lbCreatedByUserName.Text = clsGlobal.CurrentUser.UserName;
            btnRenew.Enabled = false;
            llbShowNewLicensesInfo.Enabled = false;
            llbShowLicensesHistory.Enabled = false;
        }
       
        private void frmRenewLicenseApp_Load(object sender, EventArgs e)
        {
            LoadDefaultSettings();
        }

        private void llbShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseHistory frm = new frmShowLicenseHistory(oldLicense.ApplicationID);
            frm.ShowDialog(this);
        }

        private void llbShowLicensesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(NewLicenseID);
            frm.ShowDialog(this);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want to Renew The License?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int PersonID = clsApplication.Find(oldLicense.ApplicationID).ApplicantPersonID;
                
                RenewApp = new clsApplication();
                NewLicense = new clsLicense();
                RenewApp.ApplicantPersonID = PersonID;
                RenewApp.ApplicationDate=DateTime.Now;
                RenewApp.ApplicationTypeID = ApplicationTypeID;
                RenewApp.ApplicationStatus = 3;
                RenewApp.LastStatusDate = DateTime.Now;
                RenewApp.PaidFees = AppFees;
                RenewApp.CreatedByUserID = clsGlobal.CurrentUser.UserID;

                if(RenewApp.Save())
                {
                    NewLicense.ApplicationID = RenewApp.ApplicationID;
                    NewLicense.DriverID=oldLicense.DriverID;
                    NewLicense.LicenseClass = oldLicense.LicenseClass;
                    NewLicense.Notes = string.IsNullOrWhiteSpace(tbNotes.Text) ? null : tbNotes.Text;
                    NewLicense.IssueDate=DateTime.Now;
                    NewLicense.ExpirationDate = DateTime.Now.AddYears((int)licenseClass.DefaultValidityLength);
                    NewLicense.PaidFees = licenseClass.ClassFees;
                    NewLicense.IsActive = true;
                    NewLicense.IssueReason = 2;
                    NewLicense.CreatedByUserID= clsGlobal.CurrentUser.UserID;
                    
                    if (NewLicense.Save())
                    {
                        NewLicenseID = NewLicense.LicenseID;
                        lb_RenewLicenseID.Text= NewLicenseID.ToString();
                        lb_RLAppID.Text = RenewApp.ApplicationID.ToString();
                        MessageBox.Show($"License Renewed Successfully With ID={NewLicenseID}",
                            "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        oldLicense.IsActive = false;
                        oldLicense.Save();
                        btnRenew.Enabled = false;
                        llbShowNewLicensesInfo.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show("Failed To Renew License","Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
        }
    }
}
