using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class frmListUsers : Form
    {
        private DataView _UsersDataView;
        
        private string _SelectedColumn = "";

        public frmListUsers()
        {
            InitializeComponent();
        }
        
        private void frmManageUsers_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FeatureNotImplemented()
        {
            MessageBox.Show("This Feature Is Not implemented yet.", "Not Ready!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FeatureNotImplemented();
        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FeatureNotImplemented();
        }

        private void _LoadData()
        {
            _RefreshUsersList();
            _FillFiltersInComoboBox();
            _LoadNumberOfRecords();
            cbUserFilters.SelectedItem = "None";
        }

        private void _LoadNumberOfRecords()
        {
            lbTotalRecordsNumber.Text = dvgAllUsers.RowCount.ToString();
        }
        
        private void _RefreshUsersList()
        {
            DataTable dt = clsUser.GetUsersData();

            _UsersDataView = dt.DefaultView;

            dvgAllUsers.DataSource = _UsersDataView;
        }

        private void _FillFiltersInComoboBox()
        {
            DataTable dt = clsUser.GetUsersData();


            foreach (DataColumn column in dt.Columns)
            {
                cbUserFilters.Items.Add(column.ColumnName);
            }
            cbUserFilters.Items.Add("None");
        }

        private void cbUserFilters_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbUserFilters.SelectedItem == null)
                return;

            if (cbUserFilters.SelectedItem.ToString() == "None")
            {

                tbUserFilterValue.Visible = false;
                cbFilterValue.Visible = false;
                _UsersDataView.RowFilter = "";
            }
            else if(cbUserFilters.SelectedItem.ToString() == "IsActive")
            {
                cbFilterValue.Visible = true;
                cbFilterValue.Items.Add("All");
                cbFilterValue.Items.Add("Yes");
                cbFilterValue.Items.Add("No");
                cbFilterValue.SelectedItem = "All";
                tbUserFilterValue.Visible = false;
            }
            else
            {
                tbUserFilterValue.Clear();
                tbUserFilterValue.Visible = true;
                cbFilterValue.Visible = false;
                _SelectedColumn = cbUserFilters.SelectedItem.ToString();
            }
            //MessageBox.Show(tbUserFilterValue.Visible.ToString());

        }

        private void tbFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (_UsersDataView == null || string.IsNullOrEmpty(_SelectedColumn))
                return;

            string value = tbUserFilterValue.Text.Trim().Replace("'", "''");

            if (string.IsNullOrEmpty(value))
            {
                _UsersDataView.RowFilter = "";
                return;
            }

            if (_SelectedColumn == "PersonID")
            {
                if (int.TryParse(value, out int ID))
                    _UsersDataView.RowFilter = $"PersonID = {ID}";
                else
                    _UsersDataView.RowFilter = "1 = 0";
            }
            else if(_SelectedColumn=="USerID")
            {
                if (int.TryParse(value, out int ID))
                    _UsersDataView.RowFilter = $"USERID = {ID}";
                else
                    _UsersDataView.RowFilter = "1 = 0";
                
            }
            else
            {
                _UsersDataView.RowFilter =
                    $"CONVERT([{_SelectedColumn}], 'System.String') LIKE '%{value}%'";
            }
        }
        
        private void cbFilterValue_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterValue.SelectedItem == null)
                return;

            switch (cbFilterValue.SelectedItem.ToString())
            {
                case "All":
                    _UsersDataView.RowFilter = "";
                    break;
                case "Yes":
                    _UsersDataView.RowFilter = $"IsActive = 1";
                    break;
                case "No":
                    _UsersDataView.RowFilter = $"IsActive = 0";
                    break;
            }
        }

        private void btnAddNewUser_Click(object sender, EventArgs e)
        {
            frmAddEditUser frm = new frmAddEditUser(-1);
            frm.ShowDialog(this);
        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditUser frm = new frmAddEditUser(-1);
            frm.ShowDialog(this);
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserInfo frm = new frmUserInfo(int.TryParse(dvgAllUsers.CurrentRow.Cells["UserID"].Value.ToString(), out int userID) ? userID : -1);
        
            frm.ShowDialog(this);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditUser frm = new frmAddEditUser((int)dvgAllUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog(this); 
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are you sure you want to delete User [" + dvgAllUsers.CurrentRow.Cells[0].Value + "]", "Confirm Delete", MessageBoxButtons.OKCancel) == DialogResult.OK)

            {

                //Perform Delele and refresh
                if (clsUser._DeleteUser((int)dvgAllUsers.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("User Deleted Successfully.");
                    _RefreshUsersList();
                }

                else
                    MessageBox.Show("User is not deleted.");

            }
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword(((int)dvgAllUsers.CurrentRow.Cells[0].Value));
            frm.ShowDialog(this);
        }
    }

}