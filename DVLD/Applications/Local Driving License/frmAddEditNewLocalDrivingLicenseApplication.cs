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
using System.Windows.Forms.VisualStyles;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD
{
    public partial class frmAddEditNewLocalDrivingLicenseApplication : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        private int _ID;
        private string _SelectedLicenseClass = "";
        private clsLocalDrivingLicenseApplication _LDLApp;
        private clsApplication _Application;
        public frmAddEditNewLocalDrivingLicenseApplication(int ID)
        {
            InitializeComponent();
            this._ID = ID;
            if (_ID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage2;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _FillLicenseClassesComboBox()
        {
            DataTable dt = clsLicenseClass.GetAllLicenseClasses();

            //cbLicenseClass.DataSource = 

            foreach (DataRow row in dt.Rows)
            {
                cbLicenseClass.Items.Add(row["ClassName"].ToString());
            }
        }

        private void DefaultSettings()
        {
            lbApplicationDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            _FillLicenseClassesComboBox();
            cbLicenseClass.SelectedIndex = 2;
            lbApplicationFees.Text = clsApplicationTypes.GetApplicationTypeFees(1).ToString("0");
            lbUserCreatedBy.Text = clsGlobal.CurrentUser.UserName;
        }
        
        private void LoadData()
        {
            if(_Mode == enMode.AddNew)
            {
                lblMode.Text = "New Local Driving License Application";
                
                _Application = new clsApplication();
                _LDLApp = new clsLocalDrivingLicenseApplication();
                
                return;
            }
            _LDLApp = clsLocalDrivingLicenseApplication.Find(this._ID);

            if (_LDLApp == null)
            {
                MessageBox.Show("Application with ID = " + _ID +" Not Found");
                this.Close();
                return;
            }

            _Application = clsApplication.Find(_LDLApp.ApplicationID);

            lblMode.Text = "Update Local Driving License Application";
            ctrlPersonCardWithFilter1.LoadPersonDataForUpdateMode(_Application.ApplicantPersonID.ToString());
            lb_DL_ApplicationID.Text = _LDLApp.LocalDrivingLicenseApplicationID.ToString();
            lbApplicationDate.Text = _Application.ApplicationDate.ToString();
            lbApplicationFees.Text = clsApplicationTypes.GetApplicationTypeFees(1).ToString("0");
            lbUserCreatedBy.Text = clsUser.Find(_Application.CreatedByUserID).UserName;

        }
        private void frmNewLocalDrivingApplication_Load(object sender, EventArgs e)
        {
            DefaultSettings();
            LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //_SelectedLicenseClass = cbLicenseClass.SelectedItem.ToString();

            if (_Application == null)
            {
                MessageBox.Show("Application Not Exist !", "Erorr", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int SelectedLicenseClassID = clsLicenseClass.Find(_SelectedLicenseClass).LicenseClassID;
            int getExistApplicationID = clsApplication.GetExistingApplicationID(ctrlPersonCardWithFilter1.ID, SelectedLicenseClassID);
            
            if (getExistApplicationID != -1)
            {
                MessageBox.Show($"Choose Another License Class, The Selected Person Already Have An Active Application For Selected Class With ID{getExistApplicationID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            _Application.ApplicantPersonID = ctrlPersonCardWithFilter1.ID;
            _Application.ApplicationDate = DateTime.Now;
            _Application.LastStatusDate = DateTime.Now;

            _Application.ApplicationStatus = 1;
            _Application.ApplicationTypeID = 1;
            _Application.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            _Application.PaidFees = clsApplicationTypes.GetApplicationTypeFees(1);
            if (_Application.Save())
            {

                _LDLApp.ApplicationID = _Application.ApplicationID;
                //int SelectedLicenseClassID = Convert.ToInt32(cbLicenseClass.SelectedValue);

                //_LDLApp.LicenseClassID = SelectedLicenseClassID;
                _LDLApp.LicenseClassID = SelectedLicenseClassID;

                if (_LDLApp.Save())
                {
                    MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _Mode = enMode.Update;
            lblMode.Text = "Update Local Driving License Application";
            lb_DL_ApplicationID.Text = _LDLApp.LocalDrivingLicenseApplicationID.ToString();
        }

        private void cbLicenseClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbLicenseClass.SelectedItem == null)
                return;

            _SelectedLicenseClass = cbLicenseClass.SelectedItem.ToString();
        }
    }
}
