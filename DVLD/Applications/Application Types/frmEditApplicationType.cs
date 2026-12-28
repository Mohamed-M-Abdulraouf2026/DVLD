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
    public partial class frmEditApplicationType : Form
    {
        private int TypeID;
        private clsApplicationTypes _ApplicationType;
        public frmEditApplicationType(int ID)
        {
            InitializeComponent();
            this.TypeID = ID;
        }

        private void LoadData()
        {
            _ApplicationType = clsApplicationTypes.Find(this.TypeID);
            
            if (_ApplicationType == null) 
            {
                MessageBox.Show("This form will be closed because No Type with ID = " + TypeID);
                this.Close();
                return;
            }
            
            lbl_ID.Text= _ApplicationType.ApplicationTypeID.ToString();
            tbApplicationTitle.Text=_ApplicationType.ApplicationTypeTitle.ToString();
            tbApplicationFees.Text=_ApplicationType.ApplicationFees.ToString();

        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmUpdateApplicationType_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_ApplicationType == null)
            {
                MessageBox.Show("Error Application Type Not Exist", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _ApplicationType.ApplicationTypeTitle = tbApplicationTitle.Text;
            _ApplicationType.ApplicationFees = Convert.ToDecimal(tbApplicationFees.Text);

            if (_ApplicationType.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            lbl_ID.Text = _ApplicationType.ApplicationTypeID.ToString();
        }
        
    }
}
