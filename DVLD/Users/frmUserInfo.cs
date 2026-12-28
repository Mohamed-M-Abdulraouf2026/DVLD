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
    public partial class frmUserInfo : Form
    {
        private int _userID;

        public frmUserInfo(int userID)
        {
            InitializeComponent();
            _userID = userID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void LoadUserInfo()
        {
            clsUser user = clsUser.Find(_userID);
            if (user == null)
            {
                MessageBox.Show("User Not Found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            
            ctrlPersonCard1.LoadPersonInfo(user.PersonID);

            lbUserID.Text = user.UserID.ToString();
            lbUserName.Text = user.UserName;
            lbIsActive.Text = user.IsActive==1 ? "Yes" : "No";
        }

        private void frmUserInfo_Load(object sender, EventArgs e)
        {
            LoadUserInfo();
        }
    }
}
