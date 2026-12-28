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
    public partial class frmTakeTest : Form
    {
        private int _TestTypeID;
        public string TestType { get; set; }
        private int _LDLApplicationID;
        private int _AppointmentID;
        private clsTest _Test;
        private clsLocalDrivingLicenseApplication _LDLApp;
        private clsApplication _App;
        private clsTestAppointment _TestAppointment;
        public int TestResult {  get; set; }
        public frmTakeTest(int LDLApplicationID,int testAppointmentID)
        {
            InitializeComponent();
            _LDLApplicationID = LDLApplicationID;
            _AppointmentID = testAppointmentID;
        }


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


        private void LoadDefualtSettings()
        {
            _LoadDefultSettingsOftestType();

            _LDLApp = clsLocalDrivingLicenseApplication.Find(_LDLApplicationID);
            _App = clsApplication.Find(_LDLApp.ApplicationID);
            lbDLAppID.Text = _LDLApplicationID.ToString();
            lbDrivingClassName.Text = clsLicenseClass.Find(_LDLApp.LicenseClassID).ClassName;
            lbApplicantName.Text = clsPerson.Find(_App.ApplicantPersonID).FullName;
            lbTrialsName.Text = clsTestAppointment.TrialsNumber(_LDLApplicationID, _TestTypeID).ToString();
            dtpDate.Value = DateTime.Now;
            lbBasicFees.Text = clsTestTypes.Find(_TestTypeID).TestTypeFees.ToString("0");

        }

        private void LoadData()
        {
            _TestAppointment = clsTestAppointment.Find(_AppointmentID);

            if (_TestAppointment == null)
            {
                MessageBox.Show("No Test Appointment with ID = " + _AppointmentID);
                this.Close();
                return;
            }
            lbDLAppID.Text = _LDLApplicationID.ToString();
            lbDrivingClassName.Text = clsLicenseClass.Find(_LDLApp.LicenseClassID).ClassName;
            lbApplicantName.Text = clsPerson.Find(_App.ApplicantPersonID).FullName;
            lbTrialsName.Text = clsTestAppointment.TrialsNumber(_LDLApplicationID, _TestTypeID).ToString();
            dtpDate.Value = _TestAppointment.AppointmentDate;
            lbBasicFees.Text = clsTestTypes.Find(_TestTypeID).TestTypeFees.ToString("0");
            rbPass.Checked = true;
            tbNotes.Text = "";
        }
        private void frmTakeTest_Load(object sender, EventArgs e)
        {
            LoadDefualtSettings();
            LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Save? After That You Can't Change \n" +
                "The Pass/Fail Result After You Save?", "Confirm", MessageBoxButtons.YesNo,
                MessageBoxIcon.Exclamation) == DialogResult.Yes)
            {
                _Test = new clsTest();
                _Test.TestAppointmentID = _AppointmentID;
                _Test.TestResult = rbPass.Checked ? true : false;
                _Test.Notes = !string.IsNullOrEmpty(tbNotes.Text) ? tbNotes.Text : null;
                _Test.CreatedByUserID = clsGlobal.CurrentUser.UserID;

                _TestAppointment = clsTestAppointment.Find(_AppointmentID);

                if (_Test.Save())
                {
                    _TestAppointment.IsLocked = true;
                    this.TestResult = rbFail.Checked ? 0 : 1;
                    if (_TestAppointment.Save())
                    {
                        MessageBox.Show("Data Saved Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                lbTestID.Text = _Test.TestID.ToString();
            }
        }
    }
}
