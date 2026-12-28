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
    public partial class frmPersonDetails : Form
    {

        private  int _PersonID = -1;
        //private clsPerson _Person;
        public frmPersonDetails( int personID)
        {
            InitializeComponent();
            this._PersonID = personID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //private void LoadData()
        //{
        //    if(_Person == null)
        //    {
        //        MessageBox.Show("Person Not Found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        this.Close();
        //        return;
        //    }

        //    ctrlPersonCard2.llRemoveImage.Visible = false;

        //    ctrlPersonCard2.PersonID.Text=_Person.ID.ToString();
        //    ctrlPersonCard2.PersonName.Text=_Person.FirstName+" "+_Person.SecondName+" "+_Person.ThirdName + " " + _Person.LastName;
        //    ctrlPersonCard2.NationalNo.Text=_Person.NationalNo;
            
        //    string gender = _Person.Gendor == 0 ? "Male" : "Female";
        //    ctrlPersonCard2.Gender.Text = gender;

        //    ctrlPersonCard2.Email.Text=_Person.Email;
        //    ctrlPersonCard2.Address.Text = _Person.Address;
        //    ctrlPersonCard2.DateOFBirth.Text = _Person.DateOfBirth.ToString("yyyy-MM-dd");
        //    ctrlPersonCard2.Phone.Text=_Person.Phone;
        //    ctrlPersonCard2.Country.Text = clsCountry.Find(_Person.NationalityCountryID);
        //    ctrlPersonCard2.libEditPersonInfo.MouseClick += (s, e) =>
        //    {
        //        frmAddEditPersonInfo frm = new frmAddEditPersonInfo(_PersonID);
        //        frm.ShowDialog(this);
        //    };
            
        //    if(_Person.ImagePath != "")
        //    {

        //        ctrlPersonCard2.pbGenderImg.Load(_Person.ImagePath);
        //        //ctrlPersonCard2.llRemoveImage.Visible = true;
        //    }else
        //    {
        //        ctrlPersonCard2.pbGenderImg.Image = gender == "Male" ? Properties.Resources.Male_512 : Properties.Resources.Female_512;
        //    }

        //    ctrlPersonCard2.llRemoveImage.MouseClick += (s, e) =>
        //        {
        //            ctrlPersonCard2.pbGenderImg.Image = Properties.Resources.Male_512;
        //        };
        //}

        private void frmPersonDetails_Load(object sender, EventArgs e)
        {
            //LoadData();
            ctrlPersonCard2.LoadPersonInfo(_PersonID);

        }
    }
}
