using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsApplicationTypes
    {
        public int ApplicationTypeID {  get; set; }
        
        public string ApplicationTypeTitle { get; set; }
        public decimal ApplicationFees {  get; set; }

        private clsApplicationTypes(int ApplicationTypeID, string ApplicationTypeTitle, decimal ApplicationFees)
        {
            this.ApplicationTypeID = ApplicationTypeID;
            this.ApplicationTypeTitle = ApplicationTypeTitle;
            this.ApplicationFees = ApplicationFees;
        }

        public static clsApplicationTypes  Find(int ID)
        {
            string AppTypeTitle = "";
            decimal AppFees = 0;
           
            if (clsApplicationTypeData.GetApplicationTypeInfoByID(ID, ref AppTypeTitle,ref AppFees))
            {
                return new clsApplicationTypes(ID,AppTypeTitle, AppFees);
            }
            else
                return null;
        }

        public static Decimal GetApplicationTypeFees(int ApplicationTypeId)
        {
            return clsApplicationTypes.Find(ApplicationTypeId).ApplicationFees;

        }
        public static int TotalOfRecords()
        {
            return clsApplicationTypeData.GetNumberOfApplicationTypes();
        }

        public static DataTable GetAllApplicationTypes()
        {
            return clsApplicationTypeData.GetAllApplicationTypes();
        }

        private bool _EditApplicationType()
        {
            //call DataAccess Layer 
            return clsApplicationTypeData.EditApplicationType(this.ApplicationTypeID, this.ApplicationTypeTitle, this.ApplicationFees);
        }
    
        public bool Save()
        {
            return _EditApplicationType();
        }
    }

}
