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
//clsTestTypes
namespace DVLD
{
    public partial class frmListTestTypes : Form
    {
        public frmListTestTypes()
        {
            InitializeComponent();
        }

        private void _LoadNumberOfRecords()
        {
            lbTotalRecordsNumber.Text = clsTestTypes.TotalOfRecords().ToString();
        }

        private void _RefreshTestTypesList()
        {
            dvgTestTyps.DataSource = clsTestTypes.GetAllTestTypes();
        }

        private void LoadData()
        {
            _RefreshTestTypesList();
            _LoadNumberOfRecords();
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmManageTestTypes_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void editApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUpdateTestType frm = new frmUpdateTestType((int)dvgTestTyps.CurrentRow.Cells[0].Value);
            frm.ShowDialog(this);
            _RefreshTestTypesList();
        }
    }
}
