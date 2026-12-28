using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class ctrlPersonCard : UserControl
    {
       private int _PersonID=-1;
        private clsPerson _Person;
        public ctrlPersonCard()
        {
            InitializeComponent();

            libEditPersonInfo.LinkClicked += libEditPersonInfo_LinkClicked;
            llRemoveImage.LinkClicked += llRemoveImage_LinkClicked;
        }

        public void LoadPersonInfo(int personID)
        {
            DisplayPerson(clsPerson.Find(personID));
        }

        public void LoadPersonInfo(string NationalNo)
        {
            DisplayPerson(clsPerson.Find(NationalNo));
        }

        private void DisplayPerson(clsPerson Person)
        {
            if (Person == null) 
            {
                MessageBox.Show("Person Not Found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _Person = Person;
            _PersonID = Person.ID;

            LoadData();
        }

        private void LoadData()
        {


            this.llRemoveImage.Visible = false;

            this.PersonID.Text = _Person.ID.ToString();
            this.PersonName.Text = _Person.FirstName + " " + _Person.SecondName + " " + _Person.ThirdName + " " + _Person.LastName;
            this.PersonName.ForeColor = Color.Red;
            this.NationalNo.Text = _Person.NationalNo;

            string gender = _Person.Gendor == 0 ? "Male" : "Female";
            this.Gender.Text = gender;

            this.Email.Text = _Person.Email;
            this.Address.Text = _Person.Address;
            this.DateOFBirth.Text = _Person.DateOfBirth.ToString("yyyy-MM-dd");
            this.Phone.Text = _Person.Phone;
            this.Country.Text = clsCountry.Find(_Person.NationalityCountryID);
            //this.libEditPersonInfo.LinkClicked += (s, e) =>
            //{
            //    frmAddEditPersonInfo frm = new frmAddEditPersonInfo(_PersonID);
            //    frm.ShowDialog(this);
            //};

            if (!string.IsNullOrWhiteSpace(_Person.ImagePath) && File.Exists(_Person.ImagePath))
            {
                pbGenderImg.Load(_Person.ImagePath);
                llRemoveImage.Visible = true;
            }
            else
            {
                pbGenderImg.Image = _Person.Gendor == 0
                    ? Properties.Resources.Male_512
                    : Properties.Resources.Female_512;

                llRemoveImage.Visible = false;
            }

            //else
            //{
            //    this.pbGenderImg.Image = gender == "Male" ? Properties.Resources.Male_512 : Properties.Resources.Female_512;
            //}

            //this.llRemoveImage.LinkClicked += (s, e) =>
            //{
            //    this.pbGenderImg.Image = Properties.Resources.Male_512;
            //};
        
        }

        private void libEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddEditPersonInfo frm = new frmAddEditPersonInfo(_PersonID);
            if(frm.ShowDialog(this) == DialogResult.OK)
            {
                LoadPersonInfo(_PersonID);
            }
        }

        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbGenderImg.Image = _Person.Gendor == 0 ? 
                Properties.Resources.Male_512 : Properties.Resources.Female_512;
            llRemoveImage.Visible = false;
        }
    }
}
