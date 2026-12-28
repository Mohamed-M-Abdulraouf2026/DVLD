using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsDriver
    {
        public int DriverID {  get; set; }
        public int PersonID {  get; set; }
        public int CreatedByUserID {  get; set; }
        public DateTime CreatedDate {  get; set; }

        public clsDriver() 
        {
            this.DriverID = 0;
            this.PersonID = 0;
            this.CreatedByUserID = 0;
            this.CreatedDate = DateTime.Now;
        }

        private clsDriver(int driverID,int PersonID,int CreatedByUserID,DateTime CreatedDate)
        {
            this.DriverID= driverID;
            this.PersonID= PersonID;
            this.CreatedByUserID= CreatedByUserID;
            this.CreatedDate = CreatedDate;
        }
        
        public static DataTable GetAllDrivers()
        {
            return clsDriverData.GetAllDrivers();
        }

        public static DataTable GetDriversData()
        {
            return clsDriverData.GetDriversData();
        }
        
        public static clsDriver Find(int DriverID)
        {
            int PersonID = -1;
            int CreatedByUserID = -1;
            DateTime CreatedDate = DateTime.Now;

            
            if (clsDriverData.GetDriverInfoByID(DriverID, ref PersonID,ref CreatedByUserID,
                ref CreatedDate))

                return new clsDriver(DriverID,PersonID,CreatedByUserID,CreatedDate);
            else
                return null;
        }

        public static clsDriver FindByPersonID(int PersonID)
        {
            int DriverID = -1;
            int CreatedByUserID = -1;
            DateTime CreatedDate = DateTime.Now;


            if (clsDriverData.GetDriverInfoByPersonID(PersonID, ref DriverID, ref CreatedByUserID,
                ref CreatedDate))

                return new clsDriver(DriverID, PersonID, CreatedByUserID, CreatedDate);
            else
                return null;
        }

        private bool _AddNewDriver()
        {
            //call DataAccess Layer 

            this.DriverID = clsDriverData.AddNewDriver(this.PersonID, this.CreatedByUserID, this.CreatedDate);

            return (this.DriverID != -1);
        }

        public static bool PersonIsADriver(int PersonID)
        {
            return clsDriverData.IsDriver(PersonID);
        }
        

        public bool Save()
        {
            return _AddNewDriver();
        }
    }
}
