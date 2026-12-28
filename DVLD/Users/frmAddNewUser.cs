using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class frmAddEditUser : Form
    {
        
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        
        private int _UserID;
        private clsUser _User;
        public frmAddEditUser(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
            if (_UserID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;
        }

        private void LoadData()
        {
            if (_Mode == enMode.AddNew)
            {
                lblMode.Text = "Add New User";

                _User = null;

                return;
            }

            _User = clsUser.Find(this._UserID);
            
            if (_User == null)
            {
                MessageBox.Show("This form will be closed because No User with ID = " + _UserID);
                this.Close();

                return;
            }
            
            lblMode.Text = "Update User";
            this.Text = "Update User";
            //ctrlPersonCardWithFilter1.FiltersGbDisable();
            ctrlPersonCardWithFilter1.LoadPersonDataForUpdateMode(_User.PersonID.ToString());
            lbUserID.Text = _UserID.ToString();

            tbUserName.Text = _User.UserName;
            tbPasswrod.Text = _User.Password;
            tbConfirmPasswrod.Text = _User.Password;
            tbPasswrod.Text=_User.Password;
            chkIsActive.Checked = _User.IsActive == 1 ? true : false;

        }
        
        private void btnNext_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage2;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAddEditUser_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_User == null)
            {
                if (ctrlPersonCardWithFilter1.ID == -1)
                {
                    MessageBox.Show("Please Find a Person First!");
                    return;
                }

                _User = new clsUser(ctrlPersonCardWithFilter1.ID);
            }


            _User.UserName=tbUserName.Text.Trim();
            _User.Password = tbPasswrod.Text;
            _User.IsActive = (short)(chkIsActive.Checked ? 1 : 0);
            
            if (_User.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            _Mode = enMode.Update;
            lblMode.Text = "Update User";
            lbUserID.Text = _User.UserID.ToString();
        }

        private void tbConfirmPasswrod_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbConfirmPasswrod.Text))
            {
                e.Cancel = true;
                tbConfirmPasswrod.Focus();
                errorProvider1.SetError(tbConfirmPasswrod, "Confirm Passwrod Should Have a Value!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbConfirmPasswrod, "");
            }
            if (tbConfirmPasswrod.Text != tbPasswrod.Text)
            {
                e.Cancel = true;
                tbConfirmPasswrod.Focus();
                errorProvider1.SetError(tbConfirmPasswrod, "Confirm Password Should Equal To Password!");
            }
        }

        private void tbUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbUserName.Text))
            {
                e.Cancel = true;
                tbUserName.Focus();
                errorProvider1.SetError(tbUserName, "User Name Should Have a Value!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbUserName, "");
            }
        }

        private void tbPasswrod_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbPasswrod.Text) || tbPasswrod.Text.Length != 4)
            {
                e.Cancel = true;
                tbPasswrod.Focus();
                errorProvider1.SetError(tbPasswrod, "Please Enter a valid Password");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbPasswrod, "");
            }
        }
    
    }
}
