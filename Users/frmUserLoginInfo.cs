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
    public partial class frmUserLoginInfo : Form
    {
        int _UserID;
        clsUser _User;


        public frmUserLoginInfo(int UserID)
        {
            _UserID = UserID;
            InitializeComponent();
            DVLD_PresentationLayer.Global_Classes.clsTheme.Apply(this);
        }

        private void UserLoginInfo_Load(object sender, EventArgs e)
        {
            _User = clsUser.Find(_UserID);

            if (_User == null)
            {
                MessageBox.Show("User not found.");
                this.Close();
                return;
            }
            
            

          userInfo1.LoadUserInfo(_User);
        }

        private void btnManagePeopleClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
