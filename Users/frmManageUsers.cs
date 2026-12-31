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

namespace DVLD_PresentationLayer
{
    public partial class frmManageUsers : Form
    {
        public frmManageUsers()
        {
            InitializeComponent();
            DVLD_PresentationLayer.Global_Classes.clsTheme.Apply(this);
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
            bool isNone = cbxFilterUser.Text == "All";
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

        private void contextMenuUserStrip_Opening(object sender, CancelEventArgs e)
        {
            if (dgvAllUsers.CurrentRow == null)
            {
                e.Cancel = true;
            }
        }

        private void btnManagePeopleClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form frmCreateNewUser = new frmAddEditUser(-1);
            frmCreateNewUser.ShowDialog();
            _RefreshUsersList();
        }

        private void txtUserFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((cbxFilterUser.SelectedIndex == 1 || cbxFilterUser.SelectedIndex == 3)
             && !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form UserDetails = new frmUserLoginInfo((int)dgvAllUsers.CurrentRow.Cells[0].Value);
            UserDetails.ShowDialog();

            _RefreshUsersList();
            _GetUsersCount();
        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pictureBox1_Click(sender, e);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditUser frm = new frmAddEditUser((int)dgvAllUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

            _RefreshUsersList();
            _GetUsersCount();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete user [" + dgvAllUsers.CurrentRow.Cells[0].Value + "]", "Confirm Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                //Perform Delele and refresh
                if (clsUser.DeleteUser((int)dgvAllUsers.CurrentRow.Cells[0].Value))
                {

                    MessageBox.Show("User Deleted Successfully.");
                    _RefreshUsersList();
                    _GetUsersCount();

                }
                else
                    MessageBox.Show("User was not deleted because it has data linked to it.",
                        "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frmChangePassword = new frmChangePassword((int)dgvAllUsers.CurrentRow.Cells[0].Value);
            frmChangePassword.ShowDialog();

            _RefreshUsersList();
            _GetUsersCount();
        }
    }
}
