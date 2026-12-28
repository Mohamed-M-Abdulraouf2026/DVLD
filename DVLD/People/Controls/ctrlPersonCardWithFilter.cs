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
    public partial class ctrlPersonCardWithFilter : UserControl
    {
        private string _SelectedColumn = "";
        private string _FilterValue = "";

        public int ID = -1;
        public ctrlPersonCardWithFilter()
        {
            InitializeComponent();
        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            frmAddEditPersonInfo frm = new frmAddEditPersonInfo(-1);
            frm.ShowDialog(this);
            ctrlPersonCard1.LoadPersonInfo(frm.PersonID);
        }

        private void _FillFiltersInComoboBox()
        {
            cbFilters.Items.Add("Person ID");
            cbFilters.Items.Add("National No.");
        }

        private void ctrlPersonCardWithFilter_Load(object sender, EventArgs e)
        {
            _FillFiltersInComoboBox();
            cbFilters.SelectedItem = "Person ID";
        }

        private void cbFilters_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilters.SelectedItem == null)
                return;

            _SelectedColumn = cbFilters.SelectedItem.ToString();
        }

        private void tbFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_SelectedColumn))
                return;

            string value = tbFilterValue.Text.Trim().Replace("'", "''");

            if (string.IsNullOrEmpty(value))
                return;

            _FilterValue = value;
        }

        public void FiltersGbDisable()
        {
            gbFilters.Enabled = false;
        }

        //////        
        public void LoadPersonDataForUpdateMode(string Value)
        {
            if (string.IsNullOrEmpty(Value))
            {
                return;
            }
            ctrlPersonCard1.LoadPersonInfo(int.TryParse(Value, out int ID) ? ID : -1);
            tbFilterValue.Text = Value;
            cbFilters.Text = "Person ID";
            gbFilters.Enabled = false;
        }
        private void btnFindPerson_Click(object sender, EventArgs e)
        {
            bool IsFound = false;
            if (string.IsNullOrEmpty(_SelectedColumn) || string.IsNullOrEmpty(_FilterValue))
            { 
                return; 
            }

            if (_SelectedColumn == "Person ID")
            {

                ctrlPersonCard1.LoadPersonInfo(int.TryParse(_FilterValue, out int ID) ? ID : -1);
                tbFilterValue.Text = _FilterValue;
                cbFilters.Text = _SelectedColumn;
                IsFound = true;
            }
            else if (_SelectedColumn == "National No.")
            {
                ctrlPersonCard1.LoadPersonInfo(_FilterValue);
                tbFilterValue.Text = _FilterValue;
                cbFilters.Text = _SelectedColumn;
                IsFound = true;
            }
            if(int.TryParse(ctrlPersonCard1.PersonID.Text, out int Id))
            {
                this.ID = Id;
            }
            else
            {
                this.ID = -1;
            }
            
            if(IsFound)
                btnAddNewPerson.Enabled = false;
        }

        public void LoadPersonInfoByID(int ID)
        {
            if (clsPerson.Find(ID)==null)
            {
                MessageBox.Show("Person Not Found","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }

            ctrlPersonCard1.LoadPersonInfo(ID);
            tbFilterValue.Text = ID.ToString();
            cbFilters.Text = "Person ID";
            gbFilters.Enabled = false;
        }
    }

}
