using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class frmLogin : Form
    {
        private clsUser _User;
        //private bool _IsChecked = false;
        private string rememberMeFilePath = @"E:\DLVD_Project\DVLD\RemeberMe.txt";
        public frmLogin()
        {
            InitializeComponent();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            ReadingCredentialsFromFile();
        }

        private void WrongCredentialsMessage()
        {
            MessageBox.Show("Invalid UserName/Password", "Wrong Credentials", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        private void LoginProcess()
        {
            _User = clsUser.Find(UserName.Text);

            if (_User == null)
            {
                WrongCredentialsMessage();
            }
            if (_User.UserName == null || _User.Password == null)
            {
                WrongCredentialsMessage();
                return;
            }

            if (UserName.Text != _User.UserName || password.Text != _User.Password)
            {
                WrongCredentialsMessage();
                return;
            }

            if (_User.IsActive == 0)
            {
                MessageBox.Show("Your Account is DeActivated Please Contact Your Admin", "DeActivated Account", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (_User.UserName == UserName.Text && _User.IsActive == 1 && _User.Password == password.Text)
            {

                this.WritingCredentialsOnFile(_User.UserName, _User.Password);

                clsGlobal.CurrentUser = _User;

                frmMain frm = new frmMain();
                frm.Show();
                this.Hide();
            }

        }

        private void WritingCredentialsOnFile(string userName, string Password)
        {
            if (!chkRememberMe.Checked)
            {
                File.WriteAllText(rememberMeFilePath, "");
                return;
            }

            string UserRecordData = userName + "###" + Password;
            File.WriteAllText(rememberMeFilePath, UserRecordData);
        }

        private void ReadingCredentialsFromFile()
        {
            //if(!chkRememberMe.Checked)
            //{
            //    UserName.Text = "";
            //    password.Text = "";
            //    return;
            //}

            if (!File.Exists(rememberMeFilePath))
                return;

            string UserRecordData = File.ReadAllText(rememberMeFilePath);

            string[] UserData = UserRecordData.Split(
                new string[] { "###" },
                StringSplitOptions.None);

            if (UserData.Length != 2)
                return;

            UserName.Text = UserData[0];
            password.Text = UserData[1];
            
            chkRememberMe.Checked = true;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            LoginProcess();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
