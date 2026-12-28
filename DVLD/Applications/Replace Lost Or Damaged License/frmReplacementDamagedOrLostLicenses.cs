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
    public partial class frmReplacementDamagedOrLostLicenses : Form
    {
        private int AppTypeID;
        private int oldLicenseID;
        private clsLicense oldLicense;
        private clsLicense NewLicense;
        private int NewLicenseID;
        private clsApplication ReplaceApp;
        private decimal AppFees;
        private clsLicenseClass licenseClass;
        private byte IssueReason;
        public frmReplacementDamagedOrLostLicenses()
        {
            InitializeComponent();
            ctrlDriverLicenseInfoWithFilter1.LicenseFound +=
                CtrlDriverLicenseInfoWithFilter1_LicenseFound;
        }

        private void CtrlDriverLicenseInfoWithFilter1_LicenseFound(object sender, EventArgs e)
        {
            oldLicenseID = ctrlDriverLicenseInfoWithFilter1.LicenseID;
            oldLicense = clsLicense.Find(oldLicenseID);

            bool isActive = oldLicense.IsActive;

            if (!isActive)
            {
                MessageBox.Show("Selected License is not Active,Choose An Active Licese", "Not Allowed", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            else
            {
                btnIssueReplacement.Enabled = true;
            }

            licenseClass = clsLicenseClass.Find(oldLicense.LicenseClass);
            llbShowLicensesHistory.Enabled = true;
            lbOldLicenseID.Text = oldLicenseID.ToString();
        }

        private void rbDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
            AppTypeID = 4;
            lbTypeMode.Text = "Replacement For Damaged License";
            AppFees= clsApplicationTypes.GetApplicationTypeFees(AppTypeID);
            IssueReason = 3;
            lbFees.Text = AppFees.ToString();
        }

        private void rbLostLicense_CheckedChanged(object sender, EventArgs e)
        {
            AppTypeID = 3;
            lbTypeMode.Text = "Replacement For Lost License";
            AppFees = clsApplicationTypes.GetApplicationTypeFees(AppTypeID);
            IssueReason = 4;
            lbFees.Text = AppFees.ToString();
        }

        private void llbShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseHistory frm = new frmShowLicenseHistory(oldLicense.ApplicationID);
            frm.ShowDialog(this);
        }

        private void llbShowNewLicensesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(NewLicenseID);
            frm.ShowDialog(this);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadDefaultSettings()
        {
            rbDamagedLicense.Checked = true;
            llbShowLicensesHistory.Enabled = false;
            llbShowNewLicensesInfo.Enabled = false;
            btnIssueReplacement.Enabled = false;
            //lbFees.Text = AppFees.ToString();
            lbAppDate.Text = DateTime.Now.ToShortDateString();
            lbCreatedByUserName.Text = clsGlobal.CurrentUser.UserName;
        }

        private void frmReplacementDamagedOrLostLicenses_Load(object sender, EventArgs e)
        {
            LoadDefaultSettings();
        }
        
        private void btnIssueReplacement_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want to Issue A Replacement For The License?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int PersonID = clsApplication.Find(oldLicense.ApplicationID).ApplicantPersonID;

                ReplaceApp = new clsApplication();
                NewLicense = new clsLicense();

                ReplaceApp.ApplicantPersonID = PersonID;
                ReplaceApp.ApplicationDate = DateTime.Now;
                ReplaceApp.ApplicationTypeID = AppTypeID;
                ReplaceApp.ApplicationStatus = 3;
                ReplaceApp.LastStatusDate = DateTime.Now;
                ReplaceApp.PaidFees = AppFees;
                ReplaceApp.CreatedByUserID = clsGlobal.CurrentUser.UserID;

                if (ReplaceApp.Save())
                {
                    NewLicense.ApplicationID = ReplaceApp.ApplicationID;
                    NewLicense.DriverID = oldLicense.DriverID;
                    NewLicense.LicenseClass = oldLicense.LicenseClass;
                    NewLicense.Notes = oldLicense.Notes;
                    NewLicense.IssueDate = DateTime.Now;
                    NewLicense.ExpirationDate = DateTime.Now.AddYears((int)licenseClass.DefaultValidityLength);
                    NewLicense.PaidFees = licenseClass.ClassFees;
                    NewLicense.IsActive = true;
                    NewLicense.IssueReason = IssueReason;
                    NewLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;

                    if (NewLicense.Save())
                    {
                        NewLicenseID = NewLicense.LicenseID;
                        lb_ReplacedLicenseID.Text = NewLicenseID.ToString();
                        lb_LRAppID.Text = ReplaceApp.ApplicationID.ToString();
                        MessageBox.Show($"License Replaced Successfully With ID={NewLicenseID}",
                            "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        oldLicense.IsActive = false;
                        oldLicense.Save();
                        btnIssueReplacement.Enabled = false;
                        llbShowNewLicensesInfo.Enabled = true;
                        gbReplacementFor.Enabled = false;
                    }
                    else
                    {
                        MessageBox.Show("Failed To Replace License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
        }
    }
}
