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

namespace DVLD_PresentationLayer.Users
{
    public partial class frmLoginScreen : Form
    {
        public frmLoginScreen()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (btnLogin.Enabled)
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
                    MessageBox.Show("Invalid username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else if (!user.IsActive)
                {
                    // User is not active
                    MessageBox.Show("Your account is inactive. Please contact the administrator.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    // Authentication successful
                    MessageBox.Show("Welcome, " + user.PersonInfo.FirstName + " " + user.PersonInfo.LastName + "!",
                                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);                    // Proceed to the main application or next form
                    this.Hide();
                    frmMain mainForm = new frmMain(user);
                    mainForm.ShowDialog();
                    this.Close();
                }

              }
            }
    }
}
