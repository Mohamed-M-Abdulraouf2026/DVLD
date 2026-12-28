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
    public partial class frmListDrivers : Form
    {
        private DataView _DriversView;
        private DataTable dt = clsDriver.GetDriversData();
        private string _SelectedColumn;
        public frmListDrivers()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadDriversData()
        {
            _DriversView = dt.DefaultView;            
            dvgAllDrivers.DataSource= _DriversView;
        }

        private void LoadDriversNumber()
        {
            lbTotalRecordsNumber.Text=dvgAllDrivers.RowCount.ToString();
        }

        private void _FillFiltersInComoboBox()
        {
            foreach (DataColumn column in dt.Columns)
            {
                
                cbDriversFilters.Items.Add(column.ColumnName);
            }
            cbDriversFilters.Items.Add("None");
        }


        private void frmManageDrivers_Load(object sender, EventArgs e)
        {
            LoadDriversData();
            _FillFiltersInComoboBox();
            cbDriversFilters.SelectedItem = "None";
            LoadDriversNumber();
        }

        private void cbDriversFilters_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbDriversFilters.SelectedItem == null)
                return;

            if (cbDriversFilters.SelectedItem.ToString() == "None")
            {
                tbFilterValue.Visible = false;                
            }
            else
            {
                tbFilterValue.Clear();
                tbFilterValue.Visible = true;
                
                _SelectedColumn = cbDriversFilters.SelectedItem.ToString();
            }
        }

        private void tbFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (_DriversView == null || string.IsNullOrEmpty(_SelectedColumn))
                return;

            string value = tbFilterValue.Text.Trim().Replace("'", "''");

            if (string.IsNullOrEmpty(value))
            {
                _DriversView.RowFilter = "";
                return;
            }

            if (_SelectedColumn == "DriverID" || _SelectedColumn == "PersonID" || _SelectedColumn == "ActiveLicenses")
            {
                if (int.TryParse(value, out int ID))
                    _DriversView.RowFilter = $"{_SelectedColumn} = {ID}";
                else
                    _DriversView.RowFilter = "1 = 0";
            }            
            else
            {
                _DriversView.RowFilter =
                    $"CONVERT([{_SelectedColumn}], 'System.String') LIKE '%{value}%'";
            }
            LoadDriversNumber();
        }
    }
}
