using DVLD_Business;
using System;
using System.Data;
using System.Windows.Forms;

namespace DVLD
{
    public partial class frmListLocalDrivingLicenseApplications : Form
    {
        private DataView _LDLDataView;
        private DataTable _dt = clsLocalDrivingLicenseApplication.GetLocalDrivingLicenseApplications();
        private string _SelectedColumn;
        
        public frmListLocalDrivingLicenseApplications()
        {
            InitializeComponent();
        }

        private void _FillFiltersInComoboBox()
        {
            foreach (DataColumn column in _dt.Columns)
            {
                if (column.ColumnName == "Driving Class" || column.ColumnName == "ApplicationDate" || column.ColumnName == "PassedTests")
                    continue;

                cbFilters.Items.Add(column.ColumnName);
            }
            cbFilters.Items.Add("None");
        }

        private void _RefreshApplicationsList()
        {
            _LDLDataView = _dt.DefaultView;
            dvgLocalDrivingApplications.DataSource = _LDLDataView;
        }

        private void _RecordsNumber()
        {
            lbNumberOfRecords.Text = dvgLocalDrivingApplications.RowCount.ToString();
        }

        private void _EnabledControls(DataGridViewRow currentRow)
        {
            if (currentRow == null)
                return;

            string status = currentRow.Cells[6].Value.ToString();
            int passedTests = Convert.ToInt32(currentRow.Cells[5].Value);

            secduleVisionTestToolStripMenuItem.Enabled = false;
            sechduleWrittenTestToolStripMenuItem.Enabled = false;
            sechduleStreetTestToolStripMenuItem.Enabled = false;
            issueDrivingLicesnseFirstTimeToolStripMenuItem.Enabled = false;
            showLicesneToolStripMenuItem.Enabled = false;
            CancelApplicationToolStripMenuItem.Enabled = false;

            if (status == "New" && passedTests >= 0 && passedTests < 3)
            {
                ToolStripMenuItem[] testOptions =
                {
                    secduleVisionTestToolStripMenuItem,
                    sechduleWrittenTestToolStripMenuItem,
                    sechduleStreetTestToolStripMenuItem
                };

                testOptions[passedTests].Enabled = true;
                CancelApplicationToolStripMenuItem.Enabled = true;
                editToolStripMenuItem.Enabled = true;
                deleteToolStripMenuItem.Enabled = true;
            }
            else if (passedTests == 3 && status == "New")
            {
                issueDrivingLicesnseFirstTimeToolStripMenuItem.Enabled = true;
                SechduleTestsToolStripMenuItem.Enabled = false;
                CancelApplicationToolStripMenuItem.Enabled = true;
                editToolStripMenuItem.Enabled = true;
                deleteToolStripMenuItem.Enabled = true;
            }
            else if (status == "Completed")
            {
                SechduleTestsToolStripMenuItem.Enabled = false;
                showLicesneToolStripMenuItem.Enabled = true;
                editToolStripMenuItem.Enabled = false;
                deleteToolStripMenuItem.Enabled = false;
            }
        }

        private void LoadData()
        {
            _FillFiltersInComoboBox();
            cbFilters.SelectedItem = "None";
            _RefreshApplicationsList();
            _RecordsNumber();
        }

        private void frmLocalDrivingLicenseApplications_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnAddNewApplication_Click(object sender, EventArgs e)
        {
            frmAddEditNewLocalDrivingLicenseApplication frm = new frmAddEditNewLocalDrivingLicenseApplication(-1);
            frm.ShowDialog(this);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbFilters_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilters.SelectedItem == null)
                return;
            if (cbFilters.SelectedItem.ToString() == "None")
            {
                tbFilterValue.Visible = false;
            }
            else
            {
                tbFilterValue.Clear();
                tbFilterValue.Visible = true;                
                _SelectedColumn = cbFilters.SelectedItem.ToString();
            }
        }

        private void tbFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (_LDLDataView == null || string.IsNullOrEmpty(_SelectedColumn))
                return;

            string value = tbFilterValue.Text.Trim().Replace("'", "''");

            if (string.IsNullOrEmpty(value))
            {
                _LDLDataView.RowFilter = "";
                return;
            }

            if (_SelectedColumn == "L.D.LAppID")
            {
                if (int.TryParse(value, out int ID))
                    _LDLDataView.RowFilter = $"L.D.LAppID = {ID}";
                else
                    _LDLDataView.RowFilter = "1 = 0";
            }
            //else if (_SelectedColumn == "USerID")
            //{
            //    if (int.TryParse(value, out int ID))
            //        _UsersDataView.RowFilter = $"USERID = {ID}";
            //    else
            //        _UsersDataView.RowFilter = "1 = 0";

            //}
            else
            {
                _LDLDataView.RowFilter =
                    $"CONVERT([{_SelectedColumn}], 'System.String') LIKE '%{value}%'";
            }
            _RecordsNumber();
        }

        private void CancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (dvgLocalDrivingApplications.CurrentRow.Cells[6].Value.ToString() != "New")
            {
                MessageBox.Show("You Cant Cancel This Application", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Are You Sure You Want To Cancel This Application ?", "Confirm", MessageBoxButtons.OK, MessageBoxIcon.Question) == DialogResult.OK) 
            {
                if (clsApplication.CancelApplication(clsLocalDrivingLicenseApplication.Find((int)dvgLocalDrivingApplications.CurrentRow.Cells[0].Value).ApplicationID))
                {
                    MessageBox.Show("Application Cancelled Successfully", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLocalDrivingLicenseApplicationInfo frm = new frmLocalDrivingLicenseApplicationInfo((int)dvgLocalDrivingApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog(this);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditNewLocalDrivingLicenseApplication frm =
              new frmAddEditNewLocalDrivingLicenseApplication(
              (int)dvgLocalDrivingApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog(this);
            _RefreshApplicationsList();
            _RecordsNumber();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want To Delete This Application", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question)==DialogResult.Yes)
            {
                int LDLAppID = (int)dvgLocalDrivingApplications.CurrentRow.Cells[0].Value;
                int AppID = clsLocalDrivingLicenseApplication.Find(LDLAppID).ApplicationID;

                if (clsLocalDrivingLicenseApplication.DeleteLDLApp(LDLAppID))
                {
                    if(clsApplication.DeleteApplication(AppID))
                    {
                        MessageBox.Show("Application Deleted Successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);                     
                    }
                    else
                    {
                        MessageBox.Show("Failed To Delete Application", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }                    
            }
            _RefreshApplicationsList();
            _RecordsNumber();
        }

        private void secduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTestAppointments frm = new frmTestAppointments((int)dvgLocalDrivingApplications.CurrentRow.Cells[0].Value);
            frm.TestType = "Vision Test";
            frm.ShowDialog(this);
            _RefreshApplicationsList();
            _RecordsNumber();
        }

        private void sechduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTestAppointments frm = new frmTestAppointments((int)dvgLocalDrivingApplications.CurrentRow.Cells[0].Value);
            frm.TestType = "Written Test";
            frm.ShowDialog(this);
            _RefreshApplicationsList();
            _RecordsNumber();
        }

        private void sechduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTestAppointments frm = new frmTestAppointments((int)dvgLocalDrivingApplications.CurrentRow.Cells[0].Value);
            frm.TestType = "Street Test";
            frm.ShowDialog(this);
            _RefreshApplicationsList();
            _RecordsNumber();
        }

        private void issueDrivingLicesnseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmIssueDriverLicenseFirstTime frm = new frmIssueDriverLicenseFirstTime((int)dvgLocalDrivingApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog(this);
            _RefreshApplicationsList();
            _RecordsNumber();
        }

        private void showLicesneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo((int)dvgLocalDrivingApplications.CurrentRow.Cells[0].Value, true);
            frm.ShowDialog(this);
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int AppID = clsLocalDrivingLicenseApplication.Find((int)dvgLocalDrivingApplications.CurrentRow.Cells[0].Value).ApplicationID;
            
            frmShowLicenseHistory frm = new frmShowLicenseHistory(AppID);
            frm.ShowDialog(this);
        }

        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            _EnabledControls(dvgLocalDrivingApplications.CurrentRow);
        }
    }
}