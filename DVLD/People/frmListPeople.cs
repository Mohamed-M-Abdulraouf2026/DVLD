using DVLD_Business;
using System;
using System.Data;
using System.Windows.Forms;

namespace DVLD
{
    public partial class frmListPeople : Form
    {

        private DataView _PeopleDataView;
        private string _SelectedColumn = "";
        
        public frmListPeople()
        {
            InitializeComponent();
        }

        private void OpenAddEditPersonInfoForm(int personID)
        {
            frmAddEditPersonInfo frm = new frmAddEditPersonInfo(personID);
            frm.ShowDialog(this);
            
            _RefreshPeopleList();
        }

        private void FeatureNotImplemented()
        {
            MessageBox.Show("This Feature Is Not implemented yet.", "Not Ready!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void _RefreshPeopleList()
        {
            DataTable dt = clsPerson.GetPeopleData();

            _PeopleDataView = dt.DefaultView;

            dvgAllPeople.DataSource = _PeopleDataView;
        }

        private void _LoadNumberOfRecords()
        {
            lbNumberOfRecords.Text = clsPerson.TotalOfRecords().ToString();
        }

        private void _LoadCombonents()
        {
            _RefreshPeopleList();
            _LoadNumberOfRecords();
            _FillFiltersInComoboBox();
            cbFilters.SelectedItem ="None";
        }
        
        private void frmManagePeople_Load(object sender, EventArgs e)
        {
            _LoadCombonents();
        }
        
        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenAddEditPersonInfoForm(-1);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenAddEditPersonInfoForm((int)dvgAllPeople.CurrentRow.Cells[0].Value);
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPersonDetails frm = new frmPersonDetails((int)dvgAllPeople.CurrentRow.Cells[0].Value);
            frm.ShowDialog(this);
            _RefreshPeopleList();

        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            OpenAddEditPersonInfoForm(-1);
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FeatureNotImplemented();
        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FeatureNotImplemented();
        }

        private void _FillFiltersInComoboBox()
        {
            DataTable dt=clsPerson.GetPeopleData();

            
            foreach (DataColumn column in dt.Columns)
            {
                cbFilters.Items.Add(column.ColumnName);
            }
            cbFilters.Items.Add("None");
        }

        private void _cbSelectedIndex(string filter)
        {
            _SelectedColumn = filter;

            if (_SelectedColumn == "Gender")
                _SelectedColumn = "Gendor";
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are you sure you want to delete Person [" + dvgAllPeople.CurrentRow.Cells[0].Value + "]", "Confirm Delete", MessageBoxButtons.OKCancel) == DialogResult.OK)

            {

                //Perform Delele and refresh
                if (clsPerson.DeletePerson((int)dvgAllPeople.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Person Deleted Successfully.");
                    _RefreshPeopleList();
                }

                else
                    MessageBox.Show("Person is not deleted.");

            }


        }

        private void cbFilters_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilters.SelectedItem == null)
                return;

            if (cbFilters.SelectedItem.ToString() == "None")
            {
                tbFilterValue.Clear();
                tbFilterValue.Visible = false;

                _PeopleDataView.RowFilter = "";
            }
            else
            {
                tbFilterValue.Clear();
                tbFilterValue.Visible = true;

                _cbSelectedIndex(cbFilters.SelectedItem.ToString());
            }
        }

        private void tbFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (_PeopleDataView == null || string.IsNullOrEmpty(_SelectedColumn))
                return;

            string value = tbFilterValue.Text.Trim().Replace("'", "''");

            if (string.IsNullOrEmpty(value))
            {
                _PeopleDataView.RowFilter = "";
                return;
            }

            if (_SelectedColumn == "PersonID")
            {
                if (int.TryParse(value, out int ID))
                    _PeopleDataView.RowFilter = $"PersonID = {ID}";
                else
                    _PeopleDataView.RowFilter = "1 = 0";
            }
            else
            {
                _PeopleDataView.RowFilter =
                    $"CONVERT([{_SelectedColumn}], 'System.String') LIKE '%{value}%'";
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

