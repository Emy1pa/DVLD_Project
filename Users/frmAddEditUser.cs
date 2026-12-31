using DVLD_BusinessLayer;
using DVLD_PresentationLayer.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace DVLD_PresentationLayer
{
    public partial class frmAddEditUser : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;

        int _UserID;
        clsUser _User;
        public frmAddEditUser(int UserID)
        {
            InitializeComponent();
            DVLD_PresentationLayer.Global_Classes.clsTheme.Apply(this);

            _UserID = UserID;   
            if (_UserID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            

            if(_Mode == enMode.Update)
            {
                tabControl1.SelectedTab = tabPage2;
                return;
            }

            int PersonID = personCard_Filter1.SelectedPersonID;

            if (PersonID == -1)
            {
                MessageBox.Show("Please select a person to continue.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (clsUser.IsUserExistForPersonID(PersonID))
            {
                MessageBox.Show("A user already exists for the selected person.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            tabControl1.SelectedTab = tabPage2;
        }

        private void _LoadData()
        {
            tabControl1.SelectedIndex = 0;

            if (_Mode == enMode.AddNew)
            {
                lblModeUser.Text = "Add New User";
                _User = new clsUser();
                return;
            }


            if (_Mode == enMode.Update)
            {
                _User = clsUser.Find(_UserID);

                if (_User == null)
                {
                    MessageBox.Show("User not found.");
                    this.Close();
                    return;
                }
                lblModeUser.Text = "Edit User ID = " + _UserID;

                lblUserID.Text = _User.UserID.ToString();
                txtUserName.Text = _User.UserName;
                txtPassword.Text = "";
                txtConfirmPassword.Text = "";
                chkIsActive.Checked = _User.IsActive;

                personCard_Filter1.LoadPersonInfo(_User.PersonID);
                personCard_Filter1.FilterEnabled = false;

            }
        }

        private void frmAddEditUser_Load(object sender, EventArgs e)
        {

            _LoadData();
        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            string userName = txtUserName.Text.Trim();

            if (string.IsNullOrWhiteSpace(userName))
            {
                errorUserProvider1.SetError(txtUserName, "User Name cannot be empty.");
                e.Cancel = true;
            }

            if ((_Mode == enMode.AddNew || !string.Equals(userName, _User.UserName, StringComparison.OrdinalIgnoreCase)) && clsUser.FindUserByUserName(userName))
            {
                errorUserProvider1.SetError(txtUserName, "User Name already exists.");
                e.Cancel = true;
            }
           
            else
            {
                errorUserProvider1.SetError(txtUserName, string.Empty);
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (_Mode == enMode.AddNew && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                errorUserProvider1.SetError(txtPassword, "Password cannot be empty.");
                e.Cancel = true;
            }
           
            else
            {
                errorUserProvider1.SetError(txtPassword, string.Empty);
            }

        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                errorUserProvider1.SetError(txtConfirmPassword, "Passwords do not match.");
                e.Cancel = true;
            } 
            else
            {
                errorUserProvider1.SetError(txtConfirmPassword, string.Empty);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show(
                    "Some fields are not valid. Hover over the red icons to see the error.", // message
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                ); return;
            }

            if(_Mode == enMode.AddNew)
            {
                _User.PersonID = personCard_Filter1.SelectedPersonID;
            }
            
            _User.UserName = txtUserName.Text.Trim();
            if(txtPassword.Text != "")
            {
                _User.SetPassword(txtPassword.Text);
            }

            _User.IsActive = chkIsActive.Checked;



            



            if (_User.Save())
            {
                MessageBox.Show("Data Saved Successfully.");
                _Mode = enMode.Update;
                lblModeUser.Text = "Edit User ID = " + _User.UserID;
                lblUserID.Text = _User.UserID.ToString();
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.");
        }

        private void tabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if(e.TabPage == tabPage2 && _Mode == enMode.AddNew)
            {
                if(personCard_Filter1.SelectedPersonID == -1)
                {
                    MessageBox.Show("Please select a person to continue.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    e.Cancel = true;
                }
                else if(clsUser.IsUserExistForPersonID(personCard_Filter1.SelectedPersonID))
                {
                    MessageBox.Show("A user already exists for the selected person.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    e.Cancel = true;
                }
            }
        }
    }
}
