using DVLD_Business;
using System;
using System.Windows.Forms;
namespace DVLD
{
    public partial class frmLogin : Form
    {
        private clsUser _User;                
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            string Username = "";
            string Password = "";

            if (clsGlobal.GetStoredCredentials(ref Username, ref Password))
            {
                UserName.Text = Username;
                password.Text = Password;
                chkRememberMe.Checked = true;
            }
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
                return;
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

                clsGlobal.CurrentUser = _User;

                if (chkRememberMe.Checked)
                {
                    clsGlobal.SaveCredtialsToRegistery(_User.UserName, _User.Password);
                }
                else
                {
                    clsGlobal.ClearStoredCredentials();
                }

                frmMain frm = new frmMain();
                frm.Show();
                this.Hide();

            }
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
