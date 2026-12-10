using DVLD_BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using DVLD_PresentationLayer.Global_Classes;



namespace DVLD_PresentationLayer.Users
{
    
    public partial class frmLoginScreen : Form
    {
        const string UsersFileName = "UsersInfo.txt";
        public frmLoginScreen()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            
                string username = txtUserName.Text.Trim();
                string password = txtPassword.Text.Trim();

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Please enter both username and password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    
                    return;
                }

                clsUser user = clsUser.AuthenticateUser(username, password);
                if (user == null)
                {
                    // Authentication failed
                    txtUserName.Focus();
                    MessageBox.Show("Invalid username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else if (!user.IsActive)
                {
                    // User is not active
                    txtUserName.Focus();
                    MessageBox.Show("Your account is inactive. Please contact the administrator.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                // Remember Me functionality
                if (chkRememberMe.Checked)
                {
                    clsGlobal.RememberUserNameAndPassword(username, password);
                }
                else
                {
                    clsGlobal.RememberUserNameAndPassword("", "");
                    
                }
                
                // Authentication successful
                clsGlobal.CurrentUser = user;
                this.Hide();
                frmMain mainForm = new frmMain(user);
                mainForm.ShowDialog();
                this.Close();
                

              
            
        }

        

        private void frmLoginScreen_Load(object sender, EventArgs e)
        {
            string Username = string.Empty;
            string Password = string.Empty;

            if(clsGlobal.GetStoredCredentials(ref Username, ref Password))
            {
                txtUserName.Text = Username;
                txtPassword.Text = Password;
                chkRememberMe.Checked = true;
            } else
            {
                txtUserName.Text = "";
                txtPassword.Text = "";
                chkRememberMe.Checked = false;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
