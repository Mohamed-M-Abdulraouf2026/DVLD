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
    public partial class frmUpdateTestType : Form
    {
        private int TestTypeID;
        private clsTestTypes _TestType;
        public frmUpdateTestType(int ID)
        {
            InitializeComponent();
            this.TestTypeID = ID;
        }

        private void LoadData()
        {
            _TestType = clsTestTypes.Find(this.TestTypeID);

            if (_TestType == null)
            {
                MessageBox.Show("This form will be closed because No Test Type with ID = " + TestTypeID);
                this.Close();
                return;
            }

            lblTestID.Text = _TestType.TestTypeID.ToString();
            tbTestTitle.Text = _TestType.TestTypeTitle.ToString();
            tbDescription.Text = _TestType.TestTypeDescription.ToString();
            tbTestFees.Text = _TestType.TestTypeFees.ToString();
        }

        private void frmUpdateTestType_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_TestType == null)
            {
                MessageBox.Show("Error Test Type Not Exist", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _TestType.TestTypeTitle = tbTestTitle.Text;
            _TestType.TestTypeDescription = tbDescription.Text;
            _TestType.TestTypeFees = Convert.ToDecimal( tbTestFees.Text);


            if (_TestType.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            //_TestType.TestTypeID = lblTestID.Text.ToString;

            lblTestID.Text = _TestType.TestTypeID.ToString();
        }
    
    }
}