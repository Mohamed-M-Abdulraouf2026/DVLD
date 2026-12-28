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
    public partial class frmListApplicationTypes : Form
    {
        public frmListApplicationTypes()
        {
            InitializeComponent();
        }
        private void _LoadNumberOfRecords()
        {
            lbTotalRecordsNumber.Text = clsApplicationTypes.TotalOfRecords().ToString();
        }
        
        private void _RefreshApplicationTypesList()
        {
            dvgApplicationTyps.DataSource = clsApplicationTypes.GetAllApplicationTypes();
        }

        private void LoadData()
        {
            _RefreshApplicationTypesList();
            _LoadNumberOfRecords();
        }
        
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmManageApplicationTypes_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void editApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditApplicationType frm = new frmEditApplicationType((int)dvgApplicationTyps.CurrentRow.Cells[0].Value);
            frm.ShowDialog(this);
            _RefreshApplicationTypesList();
        }

    }
}
