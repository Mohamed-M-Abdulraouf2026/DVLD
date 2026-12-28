using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DVLD_Business.clsPerson;

namespace DVLD
{
    /// </summary>
    public partial class frmAddEditPersonInfo : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };        
        private enMode _Mode;

        private int _PersonID;
        private clsPerson _Person;

        public int PersonID
        {
            get { return _PersonID; }
        }
        private string selectedFilePath = null;
        private string newImagePath = null;
        public frmAddEditPersonInfo(int personID)
        {
            InitializeComponent();
            _PersonID = personID;

            if (_PersonID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;
        }

        private void _FillCountriesInComoboBox()
        {
            DataTable dtCountries = clsCountry.GetAllCountriesNames();

            foreach (DataRow row in dtCountries.Rows)
            {
                cbCountry.Items.Add(row["CountryName"]);
            }
        }

        private void _DefaultSettings()
        {
            _FillCountriesInComoboBox();
            cbCountry.SelectedItem = "Egypt";
            rdMale.Checked = true;
        }
        private void _LoadData()
        {
            _DefaultSettings();

            if (_Mode == enMode.AddNew)
            {
                lblMode.Text = "Add New Person";
                 _Person= new clsPerson();
                this._PersonID = _Person.ID;///

                return;
            }

            _Person = clsPerson.Find(this._PersonID);

            if (_Person == null)
            {
                MessageBox.Show("This form will be closed because No Person with ID = " + _PersonID);
                this.Close();

                return;
            }

            lblMode.Text = "Update Person";
            lblPersonID.Text = _PersonID.ToString();
            tbFirstName.Text = _Person.FirstName;
            tbSecondName.Text = _Person.SecondName;
            tbThirdName.Text = _Person.ThirdName;
            tbLastName.Text = _Person.LastName;
            tbNationalNo.Text = _Person.NationalNo;
            dtpDateOfBirth.Value = _Person.DateOfBirth;
            rdFemale.Checked = _Person.Gendor==1;
            rdMale.Checked = _Person.Gendor == 0;
            tbEmail.Text = _Person.Email;
            tbPhone.Text = _Person.Phone;
            tbAddress.Text = _Person.Address;

            if (_Person.ImagePath != "")
            {
                pbGendorImg.Load(_Person.ImagePath);
            }

            llRemoveImage.Visible = (_Person.ImagePath != "");

            //this will select the country in the combobox.
            cbCountry.SelectedIndex = cbCountry.FindString(clsCountry.Find(_Person.NationalityCountryID));

        }


        private void frmAddEditPersonInfo_Load(object sender, EventArgs e)
        {

            _LoadData();
        }

        private void rdMale_CheckedChanged(object sender, EventArgs e)
        {
            pbGendorImg.Image= Properties.Resources.Male_512;
        }

        private void rdFemale_CheckedChanged(object sender, EventArgs e)
        {
            pbGendorImg.Image = Properties.Resources.Female_512;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (_Person.ImagePath != "")
            {
                pbGendorImg.Load(_Person.ImagePath);
            }

            int CountryID = clsCountry.Find(cbCountry.Text);

            _Person.FirstName = tbFirstName.Text;
            _Person.SecondName = tbSecondName.Text;
            _Person.ThirdName = tbThirdName.Text;
            _Person.LastName = tbLastName.Text;
            _Person.Email = tbEmail.Text;
            _Person.NationalNo = tbNationalNo.Text;
            _Person.Phone = tbPhone.Text;
            _Person.Address = tbAddress.Text;
            _Person.DateOfBirth = dtpDateOfBirth.Value;
            _Person.NationalityCountryID = CountryID;
            _Person.Gendor= (short)(rdFemale.Checked ? 1 : 0);

            if (!string.IsNullOrEmpty(selectedFilePath))
            {
                string extension = Path.GetExtension(selectedFilePath);

                string newFileName = Guid.NewGuid().ToString() + extension;

                string newImagePath = Path.Combine(@"E:\DVLD_Images", newFileName);

                File.Copy(selectedFilePath, newImagePath);

                _Person.ImagePath = newImagePath;
            }

            if (_Person.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                selectedFilePath = null;
            }
            else
            {
                if (newImagePath != null && File.Exists(newImagePath))
                    File.Delete(newImagePath);

                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            _Mode = enMode.Update;
            lblMode.Text = "Update Person";
            lblPersonID.Text = _Person.ID.ToString();

        }

        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbGendorImg.Image = Properties.Resources.Male_512;
            llRemoveImage.Visible = false;
        }

        private void tbFirstName_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(tbFirstName.Text))
            {
                e.Cancel = true;
                tbFirstName.Focus();
                errorProvider1.SetError(tbFirstName, "First Name Should have a Value");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbFirstName, "");
            }
        }

        private void tbSecondName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbSecondName.Text))
            {
                e.Cancel = true;
                tbSecondName.Focus();
                errorProvider1.SetError(tbSecondName, "Second Name Should have a Value");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbSecondName, "");
            }
        }

        private void tbThirdName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbThirdName.Text))
            {
                e.Cancel = true;
                tbThirdName.Focus();
                errorProvider1.SetError(tbThirdName, "Third Name Should have a Value");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbThirdName, "");
            }
        }

        private void tbLastName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbLastName.Text))
            {
                e.Cancel = true;
                tbLastName.Focus();
                errorProvider1.SetError(tbLastName, "Last Name Should have a Value");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbLastName, "");
            }
        }

        private void tbNationalNo_Validating(object sender, CancelEventArgs e)
        {
         if(clsPerson.IsPersonExists(tbNationalNo.Text))
            {
                e.Cancel = true;
                tbNationalNo.Focus();
                errorProvider1.SetError(tbNationalNo, "This National Number is used for another person.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbNationalNo, "");
            }
        }

        private void tbEmail_Validating(object sender, CancelEventArgs e)
        {
            string email = tbEmail.Text.Trim();

            if (email != "" && !IsValidEmail(email))
            {
                e.Cancel = true;
                tbEmail.Focus();
                errorProvider1.SetError(tbEmail, "Invalid Email Format!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbEmail, "");
            }
        }
        
        public static bool IsValidEmail(string email)
        {
            return email.Contains("@") &&
                   email.Contains(".") &&
                   email.IndexOf("@") > 0 &&
                   email.LastIndexOf(".") > email.IndexOf("@") + 1 &&
                   email.LastIndexOf(".") < email.Length - 1;
        }

        private void llOpenFileDialog_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Process the selected file
                selectedFilePath = openFileDialog1.FileName;
                //MessageBox.Show("Selected Image is:" + selectedFilePath); 
                pbGendorImg.Load(selectedFilePath);
                llRemoveImage.Visible = true;
                // ...
            }
        }

        

        private void tbPhone_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbPhone.Text))
            {
                e.Cancel = true;
                tbPhone.Focus();
                errorProvider1.SetError(tbPhone, "Please enter a valid phone number.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbPhone, "");
            }
        }

        private void tbPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }

        }
    }
}
