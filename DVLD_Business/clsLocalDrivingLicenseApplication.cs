using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsLocalDrivingLicenseApplication
    {
        public enum enMode { AddNew = 0, Update = 1 };

        public enum enStatus {New=1,Canceled=2,Completed=3 };

        public enStatus Status=enStatus.New;

        public enMode Mode = enMode.AddNew;

        public enStatus Statusvalue(short status)
        {
            switch (status)
            {
                case 1: return enStatus.New;
                case 2: return enStatus.Canceled;
                case 3: return enStatus.Completed;
            }
            return enStatus.New;
        }
        public int LocalDrivingLicenseApplicationID {  get; set; }
        public int ApplicationID {  get; set; }
        public int LicenseClassID {  get; set; }
      
        public static DataTable GetLocalDrivingLicenseApplications()
        {            
            return clsLocalDrivingLicenseApplicationsData.GetLocalDrivingLicenseApplications();
        }

        private bool _AddNewLocalDrivingLicenseApplication()
        {
            //call DataAccess Layer 

            this.LocalDrivingLicenseApplicationID = clsLocalDrivingLicenseApplicationsData.AddNewLocalDrivingLicenseApplication(ApplicationID, LicenseClassID);

            return (this.LocalDrivingLicenseApplicationID != -1);
        }

        private bool _UpdateLocalDrivingLicenseApplication()
        {
            //call DataAccess Layer 
            return clsLocalDrivingLicenseApplicationsData.UpdateLocalDrivingLicenseApplication(
                this.LocalDrivingLicenseApplicationID, this.ApplicationID, this.LicenseClassID);
        }

        public static clsLocalDrivingLicenseApplication Find(int ID)
        {

            int ApplicationID = -1, LicenseClassID = -1;

            if (clsLocalDrivingLicenseApplicationsData.GetLocalDrivingLicenseApplicationInfoByID(ID, ref ApplicationID, ref LicenseClassID))
            {
                return new clsLocalDrivingLicenseApplication(ID, ApplicationID, LicenseClassID);
            }
            else
                return null;
        }

        public static clsLocalDrivingLicenseApplication FindByApplicationID(int ApplicationID)
        {

            int LocalDrivingLicenseApplicationID = -1, LicenseClassID = -1;

            if (clsLocalDrivingLicenseApplicationsData.GetLocalDrivingLicenseApplicationInfoByApplicationID(ApplicationID, ref LocalDrivingLicenseApplicationID, ref LicenseClassID))
            {
                return new clsLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID, ApplicationID, LicenseClassID);
            }
            else
                return null;
        }

        public clsLocalDrivingLicenseApplication()
        {
            this.LocalDrivingLicenseApplicationID = -1;
            this.LicenseClassID = -1;
            this.ApplicationID = -1;
            this.Mode = enMode.AddNew;
            this.Status = enStatus.New;

        }

        private clsLocalDrivingLicenseApplication(int ID,int AppID, int LicenseID)
        {
            this.LocalDrivingLicenseApplicationID = ID;
            this.LicenseClassID = LicenseID;
            this.ApplicationID = AppID;
            this.Mode = enMode.Update;
        }

        public static bool DeleteLDLApp(int LDLAppID)
        {
            return clsLocalDrivingLicenseApplicationsData.DeleteLDLApp(LDLAppID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewLocalDrivingLicenseApplication())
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
                        return _UpdateLocalDrivingLicenseApplication();
                    }
            }
            return false;
        }

    }
}
