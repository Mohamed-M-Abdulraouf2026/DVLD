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
    public partial class frmTestAppointments : Form
    {
        private int _ID;
        //private bool _IsRetakeTest=false;
        private int TestResult = -1;
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        private int TestTypeID;
        public string TestType { get; set; }
        
        public frmTestAppointments(int ID)
        {
            InitializeComponent();
            _ID = ID;
        }

        private void _LoadAppointmentsData()
        {
            dvgTestAppointments.DataSource = clsTestAppointment.GetAppointmentsByDLAppInfoID(_ID, TestTypeID);
        }
        
        private void _RecordsNumber() 
        {
            lbRecordsNumber.Text = dvgTestAppointments.RowCount.ToString();
        }

        private void _LoadDefultSettingsOftestType()
        {
            switch (TestType)
            {
                case "Vision Test":
                    this.Text = "Vision Test Appointments";
                    lbTestAppointmentName.Text = "Vision Test Appointments";
                    pbTestType.Image = Properties.Resources.Vision_512;
                    TestTypeID = 1;
                    break;
                case "Written Test":
                    this.Text = "Written Test Appointments";
                    lbTestAppointmentName.Text = "Written Test Appointments";
                    pbTestType.Image = Properties.Resources.Written_Test_512;
                    TestTypeID = 2;
                    break;
                case "Street Test":
                    this.Text = "Street Test Appointments";
                    lbTestAppointmentName.Text = "Street Test Appointments";
                    pbTestType.Image = Properties.Resources.driving_test_512;
                    TestTypeID = 3;
                    break;
            }
        }
        
        private void frmTestAppointments_Load(object sender, EventArgs e)
        {
            _LoadDefultSettingsOftestType();
            ctrl_DLAppInfo_AppInfo1.LoadDLAppInfo(_ID);
            _LoadAppointmentsData();
            _RecordsNumber();
        }

        private void btnScheduleTest_Click(object sender, EventArgs e)
        {
            if (this.TestResult == 1)
            {
                MessageBox.Show("This Person Already Passed This Test Before,You Can Only Retake Faild Test", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }

            if (dvgTestAppointments.RowCount >= 1)
            {
                foreach (DataGridViewRow row in dvgTestAppointments.Rows)
                {
                    bool isLocked = Convert.ToBoolean(row.Cells["IsLocked"].Value);

                    if (isLocked == false)
                    {
                        MessageBox.Show("Person Already Has An ActiveAppointment For This Test Type You Can't" +
                            " Add New Appointment.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }

            frmScheduleTest frm = new frmScheduleTest(-1, this._ID, this.TestResult == 0 ? true : false);
            frm.TestType = TestType;
            frm.ShowDialog(this);
            _LoadAppointmentsData();
            _RecordsNumber();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmScheduleTest frm = new frmScheduleTest((int)dvgTestAppointments.CurrentRow.Cells[0].Value,this._ID);
            frm.TestType = TestType;
            frm.ShowDialog(this);
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTakeTest frm = new frmTakeTest(this._ID, (int)dvgTestAppointments.CurrentRow.Cells[0].Value);
            frm.TestType = TestType;
            TestResult = frm.TestResult;
            frm.ShowDialog(this);
            _LoadAppointmentsData();
        }
    }
}
