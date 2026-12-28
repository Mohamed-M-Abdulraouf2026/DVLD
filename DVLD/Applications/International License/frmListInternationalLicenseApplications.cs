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
    public partial class frm_InternationalLicense_Applications : Form
    {
        private DataView _ILDataView;
        private DataTable dt = clsInternationalLicense.GetAllInternationalLicenses();
        private string _SelectedColumn;
        
        public frm_InternationalLicense_Applications()
        {
            InitializeComponent();
        }

        private void _FillFiltersInComoboBox()
        {
            foreach (DataColumn column in dt.Columns)
            {                
                cbFilters.Items.Add(column.ColumnName);
            }
            cbFilters.Items.Add("None");
        }

        private void _RefreshInt_LienceseList()
        {
            _ILDataView = dt.DefaultView;
            dvgInternationalLicenses.DataSource = _ILDataView;
        }

        private void _RecordsNumber()
        {
            lbNumberOfRecords.Text = dvgInternationalLicenses.RowCount.ToString();
        }

        private void LoadData()
        {
            _FillFiltersInComoboBox();
            cbFilters.SelectedItem = "None";
            _RefreshInt_LienceseList();
            _RecordsNumber();
        }

        private void frm_InternationalLicense_Applications_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int AppID = (int)dvgInternationalLicenses.CurrentRow.Cells[1].Value;
            frmPersonDetails frm = new frmPersonDetails(clsApplication.Find(AppID).ApplicantPersonID);
            frm.ShowDialog(this);
        }

        private void showLicesneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_InternationalLicense_Info frm = new frm_InternationalLicense_Info((int)dvgInternationalLicenses.CurrentRow.Cells[0].Value);
            frm.ShowDialog(this);
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowLicenseHistory frm = new frmShowLicenseHistory((int)dvgInternationalLicenses.CurrentRow.Cells[1].Value);
            frm.ShowDialog(this);
        }

        private void btnAddNewInternationalLicense_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplications frm =new frmNewInternationalLicenseApplications();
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
            if (_ILDataView == null || string.IsNullOrEmpty(_SelectedColumn))
                return;

            string value = tbFilterValue.Text.Trim().Replace("'", "''");

            if (string.IsNullOrEmpty(value))
            {
                _ILDataView.RowFilter = "";
                return;
            }

            if (_SelectedColumn != "IssueDate" || _SelectedColumn != "ExpirationDate")
            {
                if (int.TryParse(value, out int ID))
                    _ILDataView.RowFilter = $"{_SelectedColumn} = {ID}";
                else
                    _ILDataView.RowFilter = "1 = 0";
            }
            else
            {
                _ILDataView.RowFilter =
                $"CONVERT([{_SelectedColumn}], 'System.String') LIKE '%{value}%'";
            }
            _RecordsNumber();
        }
    }
}
