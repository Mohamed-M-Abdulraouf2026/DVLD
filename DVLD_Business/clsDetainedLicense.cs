using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsDetainedLicense
    {
        public int DetainID {  get; set; }
        public int LicenseID { get; set; }
        public DateTime DetainDate {  get; set; }
        public decimal FineFees  {  get; set; }
        public int CreatedByUserID {  get; set; }
        public bool IsReleased {  get; set; }
        public DateTime? ReleaseDate {  get; set; }
        public int? ReleasedByUserID {  get; set; }
        public int? ReleaseApplicationID {  get; set; }
        private enum enMode
        {
            AddNew = 0,
            Update = 1
        }
        enMode Mode { get; set; }
        public clsDetainedLicense()
        {
            this.DetainID = -1;
            this.LicenseID = -1;
            this.DetainDate = DateTime.Now;
            this.FineFees = 0;
            this.CreatedByUserID = -1;
            this.IsReleased = false;
            this.ReleaseDate = null;
            this.ReleasedByUserID = null;
            this.ReleaseApplicationID = null;
            this.Mode= enMode.AddNew;
        }

        private clsDetainedLicense(int DetainID, int LicenseID, DateTime DetainDate,
                decimal FineFees, int CreatedByUserID, bool IsReleased, DateTime? ReleaseDate,
                int? ReleasedByUserID, int? ReleaseApplicationID)
        {
            this.DetainID = DetainID;
            this.LicenseID = LicenseID;
            this.DetainDate = DetainDate;
            this.FineFees = FineFees;
            this.CreatedByUserID = CreatedByUserID;
            this.IsReleased = IsReleased;
            this.ReleaseDate = ReleaseDate;
            this.ReleasedByUserID = ReleasedByUserID;
            this.ReleaseApplicationID = ReleaseApplicationID;
            this.Mode = enMode.Update;

        }

        public static clsDetainedLicense FindByLicenseID(int LicenseID)
        {
            int DetainID = -1, CreatedByUserID = -1;
            DateTime DetainDate = DateTime.Now;
            decimal FineFees = -1;
            bool IsReleased = false;
            DateTime? ReleaseDate = null;
            int? ReleasedByUserID = null, ReleaseApplicationID = null;

            if (clsDetainedLicensesData.GetDetainInfoByLicenseID(LicenseID, ref DetainID,
                ref DetainDate, ref FineFees, ref CreatedByUserID, ref IsReleased,
                ref ReleaseDate, ref ReleasedByUserID, ref ReleaseApplicationID))
            {
                return new clsDetainedLicense(DetainID, LicenseID, DetainDate, FineFees,
                    CreatedByUserID, IsReleased, ReleaseDate, ReleasedByUserID, ReleaseApplicationID);
            }
            else
                return null;
        }

        public static bool IsDetained(int LicenseID)
        {
            return clsDetainedLicensesData.IsDetained(LicenseID);
        }

        private bool _AddNewDetainedLicense()
        {
            this.DetainID = clsDetainedLicensesData.AddNewDetainedLicense
                (this.LicenseID, this.FineFees, this.CreatedByUserID);

            return (this.DetainID != -1);
        }

        private bool _UpdateDetainedLicense()
        {
            return clsDetainedLicensesData.UpdateDetainedLicense(this.DetainID, this.LicenseID,
                this.DetainDate, this.FineFees, this.CreatedByUserID, this.IsReleased,
                this.ReleaseDate, this.ReleasedByUserID, this.ReleaseApplicationID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewDetainedLicense())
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
                        return _UpdateDetainedLicense();
                    }
            }

            return false;
        }

        public static DataTable GetAllDetainedLicenses()
        {
            return clsDetainedLicensesData.GetAllDetainedLicenses();
        }

    }
}
