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
using static System.Net.Mime.MediaTypeNames;

namespace DVLD
{
    public partial class frmScheduleTest : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        private int _AppointmentID;
        private clsTestAppointment _TestAppointment;
        private clsLocalDrivingLicenseApplication _LDLApp;
        private clsApplication _App;
        private clsApplication _AppRetaked;

        private int _TestTypeID;
        private int _LDLApplicationID;
        public bool _IsRetakeTest { get; set; }
        public string TestType { get; set; }

        private void _LoadDefultSettingsOftestType()
        {
            switch (TestType)
            {
                case "Vision Test":
                    this.Text = "Vision Test Appointments";
                    gbScheduleTest.Text = "Vision Test Appointments";
                    pbScheduleTestType.Image = Properties.Resources.Vision_512;
                    _TestTypeID = 1;
                    break;
                case "Written Test":
                    this.Text = "Written Test Appointments";
                    gbScheduleTest.Text = "Written Test Appointments";
                    pbScheduleTestType.Image = Properties.Resources.Written_Test_512;
                    _TestTypeID = 2;
                    break;
                case "Street Test":
                    this.Text = "Street Test Appointments";
                    gbScheduleTest.Text = "Street Test Appointments";
                    pbScheduleTestType.Image = Properties.Resources.driving_test_512;
                    _TestTypeID = 3;
                    break;
            }
        }

        public frmScheduleTest(int AppointmentID,int LDLAppID,bool IsRetakeTest=false)
        {
            InitializeComponent();
            
            _AppointmentID = AppointmentID;
            _LDLApplicationID = LDLAppID;
            _IsRetakeTest = IsRetakeTest;

            if(_AppointmentID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;
        }

        private void LoadDefualtSettings()
        {
            _LoadDefultSettingsOftestType();

            _LDLApp = clsLocalDrivingLicenseApplication.Find(_LDLApplicationID);
            _App = clsApplication.Find(_LDLApp.ApplicationID);
            lbScheduleTestType.Text = _IsRetakeTest ?  "Schedule Retake Test" : "Schedule Test";

            lbDLAppID.Text = _LDLApplicationID.ToString();
            lbDrivingClassName.Text = clsLicenseClass.Find(_LDLApp.LicenseClassID).ClassName;
            lbApplicantName.Text = clsPerson.Find(_App.ApplicantPersonID).FullName;
            lbTrialsName.Text = clsTestAppointment.TrialsNumber(_LDLApplicationID, _TestTypeID).ToString();
            dtpDate.Value = DateTime.Now;

            decimal basicFees = clsTestTypes.Find(_TestTypeID).TestTypeFees;

            decimal retakeFees = _IsRetakeTest ? clsApplicationTypes.GetApplicationTypeFees(7) : 0;
            gbRetakeTest.Enabled = _IsRetakeTest ? true : false;
            
            lbBasicFees.Text = basicFees.ToString();
            lbRetakeAppFees.Text = retakeFees.ToString();

            lbRetakeTestAppID.Text = "N/A";
            lbTotalFees.Text = (basicFees + retakeFees).ToString("0");

        }

        private void _LoadData()
        {
            if (_Mode == enMode.AddNew)
            {
                _TestAppointment = new clsTestAppointment();
                return;
            }

            _TestAppointment = clsTestAppointment.Find(_AppointmentID);

            if (_TestAppointment == null)
            {
                MessageBox.Show("No Test Appointment with ID = " + _AppointmentID);
                this.Close();
                return;
            }
            //dtpDate.Value = _TestAppointment.AppointmentDate;

            lbDLAppID.Text = _LDLApplicationID.ToString();
            lbDrivingClassName.Text = clsLicenseClass.Find(_LDLApp.LicenseClassID).ClassName;
            lbApplicantName.Text = clsPerson.Find(_App.ApplicantPersonID).FullName;
            lbTrialsName.Text = clsTestAppointment.TrialsNumber(_LDLApplicationID, _TestTypeID).ToString();
            dtpDate.Value = _TestAppointment.AppointmentDate;
            decimal basicFees = clsTestTypes.Find(_TestTypeID).TestTypeFees;
            decimal retakeFees = 0;
            lbBasicFees.Text = basicFees.ToString();
            // if retake
            gbRetakeTest.Enabled = false;
            lbRetakeAppFees.Text = 0.ToString();

            lbRetakeTestAppID.Text = lbRetakeTestAppID.Text =
                _TestAppointment.RetakeTestApplicationID.HasValue?
                _TestAppointment.RetakeTestApplicationID.Value.ToString(): "N/A";

            lbTotalFees.Text = (basicFees + retakeFees).ToString("0");

            if (_TestAppointment.IsLocked)
            {
                //gbScheduleTest.Enabled = false;
                dtpDate.Enabled = false;
                lbLockedAppointmentMsg.Visible = true;
                gbRetakeTest.Enabled = true; /// if passed  no need for retake test
                btnSave.Enabled = false;
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmScheduleTest_Load(object sender, EventArgs e)
        {
            LoadDefualtSettings();
            _LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _TestAppointment.LocalDrivingLicenseApplicationID = _LDLApplicationID;
            _TestAppointment.TestTypeID = _TestTypeID;
            _TestAppointment.AppointmentDate = dtpDate.Value;
            _TestAppointment.PaidFees = decimal.TryParse(lbTotalFees.Text, out decimal result) ? result : 0;
            _TestAppointment.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            _TestAppointment.IsLocked = false;

            if (_IsRetakeTest && _Mode == enMode.AddNew)
            {
                _AppRetaked = new clsApplication();


                //_App.ApplicationID
                _AppRetaked.ApplicantPersonID = _App.ApplicantPersonID;
                _AppRetaked.ApplicationDate = System.DateTime.Now;
                _AppRetaked.ApplicationTypeID = 7;
                _AppRetaked.ApplicationStatus = _App.ApplicationStatus;
                _AppRetaked.LastStatusDate = System.DateTime.Now;
                _AppRetaked.PaidFees = clsApplicationTypes.GetApplicationTypeFees(7);
                _AppRetaked.CreatedByUserID = clsGlobal.CurrentUser.UserID;

                if (_AppRetaked.Save())
                {
                    _TestAppointment.RetakeTestApplicationID = _AppRetaked.ApplicationID;
                }
                else
                {
                    MessageBox.Show("Error: Retake Application Not Saved .", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if (_TestAppointment.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _Mode = enMode.Update;
                this.Close();
            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
