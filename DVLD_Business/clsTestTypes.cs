using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsTestTypes
    {
        public int TestTypeID {  get; set; }
        public  string TestTypeTitle {  get; set; }
        public string TestTypeDescription { get; set; }

        public decimal TestTypeFees { get; set; }

        private clsTestTypes(int TestTypeID, string TestTypeTitle, string TestTypeDescription, decimal TestTypeFees)
        {
            this.TestTypeID = TestTypeID;
            this.TestTypeTitle = TestTypeTitle;
            this.TestTypeDescription = TestTypeDescription;
            this.TestTypeFees = TestTypeFees;
        }

        public static clsTestTypes Find(int ID)
        {
            string TestTypeTitle = "";
            string TestTypeDescription = "";

            decimal TestTypeFees = 0;

            if (clsTestTypesData.GetTestTypeInfoByID(ID, ref TestTypeTitle, ref TestTypeDescription, ref TestTypeFees))
            {
                return new clsTestTypes(ID, TestTypeTitle, TestTypeDescription, TestTypeFees);
            }
            else
                return null;
        }

        public static clsTestTypes Find(string TestTypeTitle)
        {
            int TestTypeID = 0;
            string TestTypeDescription = "";

            decimal TestTypeFees = 0;

            if (clsTestTypesData.GetTestTypeInfoByTitle(TestTypeTitle, ref TestTypeID, ref TestTypeDescription, ref TestTypeFees))
            {
                return new clsTestTypes(TestTypeID, TestTypeTitle, TestTypeDescription, TestTypeFees);
            }
            else
                return null;
        }


        public static int TotalOfRecords()
        {
            return clsTestTypesData.GetNumberOfTestTypes();
        }

        public static DataTable GetAllTestTypes()
        {
            return clsTestTypesData.GetAllTestTypes();
        }
        
        private bool _EditTestType()
        {
            //call DataAccess Layer 
            return clsTestTypesData.EditTestType(this.TestTypeID, this.TestTypeTitle, this.TestTypeDescription,this.TestTypeFees);
        }
        
        public bool Save()
        {
            return _EditTestType();
        }

    }
}


