using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsUser
    {
        public enum enMode { AddNew = 0, Update = 1 };

        public enMode Mode = enMode.AddNew;

        public int PersonID { get; set; }
        public int UserID { get; set; }
        public string UserName { get; set; }

        public string Password { get; set; }

        public short IsActive { get; set; }

        public string FullName
        {
            get
            {
                if (this.Person != null)
                {
                    return this.Person.FirstName + " " + this.Person.SecondName + " " + this.Person.ThirdName + " " + this.Person.LastName;
                }
                else
                    return "";
            }
        }

        public clsPerson Person { get; set; }

        public clsUser()
        {
            this.PersonID = -1;
            this.UserID = -1;
            this.UserName = "";
            this.Password = "";
            this.IsActive = -1;
            this.Person = clsPerson.Find(PersonID);
            this.Mode = enMode.AddNew;
        }

        public clsUser(int personID)
        {
            this.Person = clsPerson.Find(personID);
            this.UserID = -1;
            this.UserName = "";
            this.Password = "";
            this.IsActive = -1;
            this.PersonID = personID;
            this.Mode = enMode.AddNew;
        }

        private clsUser(int PersonID, int UserID, string UserName, string Password, short IsActive)
        {
            this.PersonID = PersonID;
            this.UserID = UserID;
            this.UserName = UserName;
            this.Password = Password;
            this.IsActive = IsActive;
            this.Person = clsPerson.Find(PersonID);
            this.Mode = enMode.Update;
        }

        public static clsUser Find(int UserID)
        {
            string UserName = "", Password = "";

            short IsActive = -1;
            int PersonID = -1;

            if (clsUserData.GetUserInfoByID(UserID, ref PersonID, ref UserName, ref Password, ref IsActive))
            {
                return new clsUser(PersonID, UserID, UserName, Password, IsActive);
            }
            else
                return null;
        }

        public static clsUser Find(string UserName)
        {
            string Password = "";
            short IsActive = -1;
            int PersonID = -1;
            int UserID = -1;

            if (clsUserData.GetUserInfoByUserName(UserName, ref UserID, ref PersonID, ref Password, ref IsActive))
            {
                return new clsUser(PersonID, UserID, UserName, Password, IsActive);
            }
            else
                return null;
        }

        public static int TotalOfRecords()
        {
            return clsUserData.GetTotalNumberOfRecords();
        }

        public static DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }

        public static DataTable GetUsersData()
        {
            DataTable dt = clsUserData.GetAllUsers();
            dt.Columns.Remove("Password");
            dt.Columns.Add("FullName", typeof(string));

            dt.Columns["FullName"].SetOrdinal(2);

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                clsUser user = clsUser.Find((int)dt.Rows[i]["UserID"]);
                dt.Rows[i]["FullName"] = user.FullName;
            }
            return dt;
        }

        private bool _AddNewUsers()
        {
            //call DataAccess Layer 

            this.UserID = clsUserData.AddNewUser(this.UserName, this.PersonID, this.Password,this.IsActive);

            return (this.UserID != -1);
        }

        private bool _UpdateUsers()
        {
            //call DataAccess Layer 
            return clsUserData.UpdateUser(this.UserID, this.UserName, this.Password, this.IsActive);
        }
        
        public static bool _DeleteUser(int ID)
        {
            //call DataAccess Layer 
            return clsUserData.DeleteUser(ID);
        }
        
        public bool IsUserExists()
        {
            //call DataAccess Layer 
            return clsUserData.IsUserExists(this.UserID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUsers())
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
                        return _UpdateUsers();
                    }
            }
            return false;
        }

    }
}

