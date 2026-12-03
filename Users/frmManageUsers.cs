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
        }

        private void _RefreshUsereList()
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
           _RefreshUsereList();
           _GetUsersCount();
            cbxFilterUser.SelectedIndex = 0;
        }
    }
}
