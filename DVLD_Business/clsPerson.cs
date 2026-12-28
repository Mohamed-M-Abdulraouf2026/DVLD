using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsPerson
    {
        public enum enMode { AddNew = 0, Update = 1 };

        public enMode Mode = enMode.AddNew;

        public int ID { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public short Gendor { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int NationalityCountryID { get; set; }
        public string ImagePath { get; set; }

        public string FullName
        {
            get
            {
                return FirstName + " " + SecondName + " " + ThirdName + " " + LastName;
            }
        }

        public clsPerson()
        {
            this.ID = -1;
            this.NationalNo = "";
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.DateOfBirth = DateTime.Now;
            this.Gendor = -1;
            this.Address = "";
            this.Phone = "";
            this.Email = "";
            this.NationalityCountryID = -1;
            this.ImagePath = "";
            this.Mode = enMode.AddNew;
        }

        private clsPerson(int ID, string NationalNo, string FirstName, string SecondName, string ThirdName,
            string LastName, DateTime DateOfBirth, short Gendor, string Address,
            string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            this.ID = ID;
            this.NationalNo = NationalNo;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this.Gendor = Gendor;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this.NationalityCountryID = NationalityCountryID;
            this.ImagePath = ImagePath;
            this.Mode = enMode.Update;
        }

        public static clsPerson Find(int ID)
        {
            string NationalNo = "", FirstName = "", SecondName = "", ThirdName = "", LastName = "",
               Address = "", Phone = "", Email = "", ImagePath = "";

            DateTime DateOfBirth = DateTime.Now;

            short Gendor = -1;
            int NationalityCountryID = -1;

            if (clsPersonData.GetPersonInfoByID(ID, ref NationalNo,
                ref FirstName, ref SecondName, ref ThirdName, ref LastName,
                ref DateOfBirth, ref Gendor, ref Address, ref Phone,
                ref Email, ref NationalityCountryID, ref ImagePath))

                return new clsPerson(ID, NationalNo, FirstName, SecondName, ThirdName, LastName,
                    DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath);
            else
                return null;
        }

        public static clsPerson Find(string NationalNo)
        {
            string FirstName = "", SecondName = "", ThirdName = "", LastName = "",
               Address = "", Phone = "", Email = "", ImagePath = "";

            DateTime DateOfBirth = DateTime.Now;

            short Gendor = -1;
            int NationalityCountryID = -1,ID=-1;

            if (clsPersonData.GetPersonInfoByNationalNo(NationalNo,ref ID,
                ref FirstName, ref SecondName, ref ThirdName, ref LastName,
                ref DateOfBirth, ref Gendor, ref Address, ref Phone,
                ref Email, ref NationalityCountryID, ref ImagePath))

                return new clsPerson(ID, NationalNo, FirstName, SecondName, ThirdName, LastName,
                    DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath);
            else
                return null;
        }

        public static int TotalOfRecords()
        {
            return clsPersonData.GetTotalNumberOfRecords();
        }

        public static DataTable GetPeopleData()
        {
            return clsPersonData.GetPeopleData();
        }

        //public static DataTable GetAllPeople()
        //{
        //    return clsPersonData.GetAllPeople();
        //}

        private bool _AddNewPerson()
        {
            //call DataAccess Layer 

            this.ID = clsPersonData.AddNewPerson(this.NationalNo, this.FirstName, this.SecondName,
                this.ThirdName,this.LastName, this.DateOfBirth,this.Gendor,
                this.Address, this.Phone, this.Email,this.NationalityCountryID, this.ImagePath);

            return (this.ID != -1);
        }

        private bool _UpdatePerson()
        {
            //call DataAccess Layer 
            return clsPersonData.UpdatePerson(this.ID, this.NationalNo, this.FirstName, this.SecondName,
                this.ThirdName, this.LastName, this.DateOfBirth, this.Gendor,
                this.Address, this.Phone, this.Email, this.NationalityCountryID, this.ImagePath);
        }

        public static bool DeletePerson(int ID)
        {
            //call DataAccess Layer 
            return clsPersonData.DeletePerson(ID);
        }

        private bool _IsPersonExists()
        {
            //call DataAccess Layer 
            return clsPersonData.IsPersonExists(this.ID);
        }

        private bool _IsPersonExistsByNationalNo()
        {
            //call DataAccess Layer 
            return clsPersonData.IsPersonExists(this.NationalNo);
        }

        public static bool IsPersonExists(string NationalNo)
        {
            //call DataAccess Layer 
            return clsPersonData.IsPersonExists(NationalNo);
        }

        public static bool IsPersonExists(int ID)
        {
            //call DataAccess Layer 
            return clsPersonData.IsPersonExists(ID);
        }
        
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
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
                        return _UpdatePerson();
                    }
            }
            return false;
        }
    }
}
