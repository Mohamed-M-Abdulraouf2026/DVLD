using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsTestAppointment
    {
        public enum enMode { AddNew = 0, Update = 1 };

        public enMode Mode = enMode.AddNew;

        public int TestAppointmentID { get; set; }
        public int TestTypeID { get; set; }
        public int LocalDrivingLicenseApplicationID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsLocked { get; set; }
        public int? RetakeTestApplicationID { get; set; }

        public clsTestAppointment()
        {
            TestAppointmentID = 0;
            TestTypeID = 0;
            LocalDrivingLicenseApplicationID = 0;
            AppointmentDate = DateTime.MinValue;
            PaidFees = 0.0m;
            CreatedByUserID = 0;
            IsLocked = false;
            RetakeTestApplicationID = null;
            Mode = enMode.AddNew;
        }

        private clsTestAppointment(int TestAppointmentID, int TestTypeID,
            int LocalDrivingLicenseApplicationID,DateTime AppointmentDate,
            decimal PaidFees, int CreatedByUserID,bool IsLocked,int? RetakeTestApplicationID)
        {
            this.TestAppointmentID = TestAppointmentID;
            this.TestTypeID = TestTypeID;
            this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            this.AppointmentDate = AppointmentDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.IsLocked = IsLocked;
            this.RetakeTestApplicationID = RetakeTestApplicationID;
            this.Mode = enMode.Update;
        }

        public static DataTable GetAppointmentsByDLAppInfoID(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            return clsTestAppointmentsData.GetAppointmentsByDLAppInfoID(LocalDrivingLicenseApplicationID, TestTypeID);
        }

        private bool _AddNewAppointment()
        {
            //call DataAccess Layer 

            this.TestAppointmentID = clsTestAppointmentsData.AddNewAppointment(this.TestTypeID, this.LocalDrivingLicenseApplicationID,
                this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.IsLocked, this.RetakeTestApplicationID);

            return (this.TestAppointmentID != -1);
        }

        private bool _UpdateAppointment()
        {
            //call DataAccess Layer 
            return clsTestAppointmentsData.UpdateAppointment(this.TestAppointmentID, this.TestTypeID, this.LocalDrivingLicenseApplicationID,
                this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.IsLocked, this.RetakeTestApplicationID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewAppointment())
                    {
                        this.Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    {
                        return _UpdateAppointment();
                    }
            }
            return false;
        }

        public static clsTestAppointment Find(int AppointmentID)
        {
            int TestTypeID = -1, CreatedByUserID = -1;
            int?RetakeTestApplicationID=null;
            int LocalDrivingLicenseApplicationID=-1; DateTime AppointmentDate=System.DateTime.Now;
            decimal PaidFees = -1;
            bool IsLocked = false;

            if (clsTestAppointmentsData.GetTestAppointmentInfoByID(AppointmentID, ref TestTypeID,
                ref LocalDrivingLicenseApplicationID, ref AppointmentDate,ref PaidFees, ref CreatedByUserID,ref IsLocked, ref RetakeTestApplicationID))
            {
                return new clsTestAppointment(AppointmentID, TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate,
                    PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID);
            }
            else
                return null;
        }

        public static int TrialsNumber(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            return clsTestAppointmentsData.GetTrialsNumber(LocalDrivingLicenseApplicationID, TestTypeID);
        }
    }
}
