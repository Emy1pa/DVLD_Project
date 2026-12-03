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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DVLD_PresentationLayer
{
    public partial class frmManageUsers : Form
    {
        public frmManageUsers()
        {
            InitializeComponent();
        }

        private void _RefreshUsersList()
        {
            dgvAllUsers.DataSource = clsUser.GetAllUsers();
            lblUserRecords.Text = dgvAllUsers.Rows.Count.ToString();
        }

        private void _GetUsersCount()
        {
            int usersCount = clsUser.GetALLUsersCount();
            lblUserRecords.Text = usersCount.ToString();
        }

        private void frmManageUsers_Load(object sender, EventArgs e)
        {
           _RefreshUsersList();
           _GetUsersCount();
            cbxFilterUser.SelectedIndex = 0;
        }


        private void cbxFilterUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isNone = cbxFilterUser.Text == "None";
            bool isActive = cbxFilterUser.Text == "Is Active";

            txtUserFilter.Visible = !isNone && !isActive;
            cbxActiveUsers.Visible = isActive;
            cbxActiveUsers.Enabled = isActive;
            txtUserFilter.Clear();
            if (isActive)
                cbxActiveUsers.SelectedIndex = 0;

            _RefreshUsersList();

            if (txtUserFilter.Visible)
                txtUserFilter.Focus();
        }

        private void _ShowSingleUser(clsUser user)
        {
            if (user == null)
                dgvAllUsers.DataSource = new List<clsUser>();
            else
                dgvAllUsers.DataSource = new List<clsUser> { user };
        }

        private void txtUserFilter_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserFilter.Text))
            {
                _RefreshUsersList();
                return;
            }

            switch (cbxFilterUser.SelectedIndex)
            {

                case 1:
                    dgvAllUsers.DataSource = clsUser.GetUsersByUserID(int.TryParse(txtUserFilter.Text, out int UserID) ? UserID : -1);
                    break;
                case 2:
                    dgvAllUsers.DataSource = clsUser.GetUsersByUserName(txtUserFilter.Text);
                    break;
                case 3: dgvAllUsers.DataSource = clsUser.GetUserByPersonID(int.TryParse(txtUserFilter.Text, out int PersonID) ? PersonID : -1); break;
                case 4: dgvAllUsers.DataSource = clsUser.GetUsersByFullName(txtUserFilter.Text); break;


            }

            lblUserRecords.Text = dgvAllUsers.Rows.Count.ToString();

        }

        private void cbxActiveUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxActiveUsers.SelectedIndex == 0)
            {
                _RefreshUsersList();
            }
            else if (cbxActiveUsers.SelectedIndex == 1)
            {
                dgvAllUsers.DataSource = clsUser.GetUsersByIsActive();
                lblUserRecords.Text = dgvAllUsers.Rows.Count.ToString();

            }
            else if (cbxActiveUsers.SelectedIndex == 2)
            {
                dgvAllUsers.DataSource = clsUser.GetUsersByIsNotActive();
                lblUserRecords.Text = dgvAllUsers.Rows.Count.ToString();

            }
        }
    }
}
