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
    public partial class frmListDetainLicense : Form
    {
        private DataView _DetainedLDataView;
        private DataTable dt = clsDetainedLicense.GetAllDetainedLicenses();
        private string _SelectedColumn;        
        public frmListDetainLicense()
        {
            InitializeComponent();
        }

        private void _FillFiltersInComoboBox()
        {
            foreach (DataColumn column in dt.Columns)
            {
                if (new[] { "L.ID", "D.Date", "Fine Fees", "Release Date" }.Contains(column.ColumnName))
                    continue;
                cbFilters.Items.Add(column.ColumnName);
            }
            cbFilters.Items.Add("None");
        }

        private void _RefreshDetainedLienceseList()
        {
            _DetainedLDataView = dt.DefaultView;
            dvgDetainedLicenses.DataSource = _DetainedLDataView;
        }
        
        private void _RecordsNumber()
        {
            lbNumberOfRecords.Text = dvgDetainedLicenses.RowCount.ToString();
        }

        private void LoadData()
        {
            _FillFiltersInComoboBox();
            cbFilters.SelectedItem = "None";
            _RefreshDetainedLienceseList();
            _RecordsNumber();
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ManageDetainLicense_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void relaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicense frm = new frmReleaseDetainedLicense((int)dvgDetainedLicenses.CurrentRow.Cells[1].Value);         
            frm.ShowDialog(this);
            _RefreshDetainedLienceseList();
            _RecordsNumber();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dvgDetainedLicenses.CurrentRow.Cells[1].Value;
            frmShowLicenseHistory frm = new frmShowLicenseHistory(clsLicense.Find(LicenseID).ApplicationID);
            frm.ShowDialog(this);
        }

        private void showLicesneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo((int)dvgDetainedLicenses.CurrentRow.Cells[1].Value);
            frm.ShowDialog(this);
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dvgDetainedLicenses.CurrentRow.Cells[1].Value;
            int PersonID = clsApplication.Find(clsLicense.Find(LicenseID).ApplicationID).ApplicantPersonID;

            frmPersonDetails frm = new frmPersonDetails(PersonID);
            frm.ShowDialog(this);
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
            if (_DetainedLDataView == null || string.IsNullOrEmpty(_SelectedColumn))
                return;

            string value = tbFilterValue.Text.Trim().Replace("'", "''");

            if (string.IsNullOrEmpty(value))
            {
                _DetainedLDataView.RowFilter = "";
                return;
            }

            if (_SelectedColumn == "D.ID" || _SelectedColumn == "Is Released" || _SelectedColumn == "Release App.ID")
            {
                if (int.TryParse(value, out int ID))
                    _DetainedLDataView.RowFilter = $"{_SelectedColumn} = {ID}";
                else
                    _DetainedLDataView.RowFilter = "1 = 0";
            }
            else
            {
                _DetainedLDataView.RowFilter =
                $"CONVERT([{_SelectedColumn}], 'System.String') LIKE '%{value}%'";
            }
            _RecordsNumber();
        }

        private void btnDetainLicense_Click(object sender, EventArgs e)
        {
            frmDetainLicense frm = new frmDetainLicense();
            frm.ShowDialog(this);
            _RefreshDetainedLienceseList();
            _RecordsNumber();
        }

        private void btnRealseLicense_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicense frm = new frmReleaseDetainedLicense(-1);
            frm.ShowDialog(this);
            _RefreshDetainedLienceseList();
            _RecordsNumber();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            relaseDetainedLicenseToolStripMenuItem.Enabled =
                clsDetainedLicense.IsDetained(
                    (int)dvgDetainedLicenses.CurrentRow.Cells[1].Value)
                && !(bool)dvgDetainedLicenses.CurrentRow.Cells[3].Value;
            
            _RefreshDetainedLienceseList();
            _RecordsNumber();
        }
    }
}
