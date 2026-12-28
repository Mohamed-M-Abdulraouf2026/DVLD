using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsTest
    {
        //public enum enMode { AddNew = 0, Update = 1 };

        //public enMode Mode = enMode.AddNew;
        public int TestID { get; set; }
        public int TestAppointmentID { get; set; }
        public bool TestResult { get; set; }
        public string Notes { get; set; }
        public int CreatedByUserID { get; set; }
        
        public static int GettNumberOfPassedTests(int LocalDrivingLicenseID)
       {
            return clsTestData.GetNumberOfPassedTestsByLDLA(LocalDrivingLicenseID);
       }

        public clsTest()
        {
            TestID = 0;
            TestAppointmentID = 0;
            TestResult = false;
            Notes = "";
            CreatedByUserID = 0;
            //Mode = enMode.AddNew;
        }

        private clsTest(int TestID, int TestAppointmentID, bool TestResult, string Notes, int CreatedByUserID)
        {
            this.TestID = TestID;
            this.TestAppointmentID = TestAppointmentID;
            this.TestResult = TestResult;
            this.Notes = Notes;
            this.CreatedByUserID = CreatedByUserID;
            //this.Mode = enMode.Update;
        }
        
        private bool _AddNewTest()
        {
            this.TestID = clsTestData.AddNewTest(this.TestAppointmentID, this.TestResult, this.Notes, this.CreatedByUserID);
            return (this.TestID != -1);
        }

        //private bool _UpdateTest()
        //{
        //    return clsTestData.UpdateTest(this.TestID, this.TestAppointmentID, this.TestResult, this.Notes, this.CreatedByUserID);
        //}

        public bool Save()
        {
            return _AddNewTest();
        }

        public static clsTest Find(int TestID)
        {
            string Notes = "";
            bool TestResult = false;
            int TestAppointmentID = -1, CreatedByUserID = -1;

            if (clsTestData.GetTestInfoByID(TestID, ref TestAppointmentID,
                ref TestResult, ref Notes,ref CreatedByUserID))
            {
                return new clsTest(TestID, TestAppointmentID, TestResult, Notes, CreatedByUserID);
            }
            else
                return null;
        }

    }
}
