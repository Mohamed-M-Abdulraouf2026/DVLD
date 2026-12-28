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
    public partial class frmChangePassword : Form
    {
        private int _userID;
        private clsUser _User;
        
        public frmChangePassword(int userID)
        {
            InitializeComponent();
            this._userID = userID;

            _User = clsUser.Find(this._userID);
        }
        private void LoadUserInfo()
        {
            clsUser user = clsUser.Find(_userID);
            if (user == null)
            {
                MessageBox.Show("User Not Found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            ctrlPersonCard1.LoadPersonInfo(user.PersonID);

            lbUserID.Text = user.UserID.ToString();
            lbUserName.Text = user.UserName;
            lbIsActive.Text = user.IsActive == 1 ? "Yes" : "No";
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            LoadUserInfo();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_User == null)
            {
                MessageBox.Show($"User With ID {_User.UserID} Not Found", "User Not Found", MessageBoxButtons.OKCancel);
                return;
            }
            
            if (tbCurrentPassword.Text != _User.Password)
            {
                MessageBox.Show("You Enter Wrong Password", "Wrong Password", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                return;
            }

            _User.Password = tbNewPassword.Text;           

            if (_User.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


            //_Mode = enMode.Update;
            //lblMode.Text = "Update User";
            //lbUserID.Text = _User.UserID.ToString();
            //else
            //{
            //    MessageBox.Show("Data")
            //}

        }

        private void tbConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
         
            if (string.IsNullOrWhiteSpace(tbConfirmPassword.Text))
            {
                e.Cancel = true;
                tbConfirmPassword.Focus();
                errorProvider1.SetError(tbConfirmPassword, "Confirm Passwrod Should Have a Value!");
                btnSave.Enabled = false;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbConfirmPassword, "");
                btnSave.Enabled = true;
            }
            if (tbConfirmPassword.Text != tbConfirmPassword.Text)
            {
                e.Cancel = true;
                tbConfirmPassword.Focus();
                errorProvider1.SetError(tbConfirmPassword, "Confirm Password Should Equal To Password!");
                btnSave.Enabled = false;
            }
        }

        private void tbNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbNewPassword.Text))
            {
                e.Cancel = true;
                tbNewPassword.Focus();
                errorProvider1.SetError(tbNewPassword, "Please Enter Your New Password!");
                btnSave.Enabled = false;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbNewPassword, "");
                btnSave.Enabled = true;
            }
        }

    }
}
