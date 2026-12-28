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
    public partial class frmShowLicenseHistory : Form
    {
        private int AppID;
        private int PersonID;
        public frmShowLicenseHistory(int AppID)
        {
            InitializeComponent();
            this.AppID = AppID;
        }

        private void LoadLocalLicensesData()
        {
            dvgLocalLicesnes.DataSource = clsLicense.GetLocalLicensesbyPersonID(PersonID);
        }
        
        private void LocalLicesnesNumber()
        {
            lbNumberOfLocalLicenses.Text= dvgLocalLicesnes.RowCount.ToString();
        }

        private void InternationalLicensesNumber()
        {
            lbNumberOfInternationalLicenses.Text = dvgInternationalLicenses.RowCount.ToString();
        }

        private void LoadInternationalLicensesData()
        {
            dvgInternationalLicenses.DataSource = clsInternationalLicense.GetInternationalLicensesByPersonID(PersonID);
        }

        private void GetPersonID(int App_ID)
        {            
            PersonID=clsApplication.Find(AppID).ApplicantPersonID;
        }

        private void frmShowLicenseHistory_Load(object sender, EventArgs e)
        {
            GetPersonID(AppID);
            ctrlPersonCardWithFilter1.LoadPersonInfoByID(PersonID);
            LoadLocalLicensesData();
            LocalLicesnesNumber();
            LoadInternationalLicensesData();
            InternationalLicensesNumber();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo((int)dvgLocalLicesnes.CurrentRow.Cells[0].Value);
            frm.ShowDialog(this);
        }

        private void showLicenseInfoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm_InternationalLicense_Info frm = new frm_InternationalLicense_Info((int)dvgInternationalLicenses.CurrentRow.Cells[0].Value);
            frm.ShowDialog(this);
        }
    }
}
