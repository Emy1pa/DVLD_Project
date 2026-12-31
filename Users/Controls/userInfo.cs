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
    public partial class userInfoCard : UserControl
    {
        public userInfoCard()
        {
            InitializeComponent();
            DVLD_PresentationLayer.Global_Classes.clsTheme.Apply(this);
        }

        public void LoadUserInfo(clsUser User)
        {
            if (User == null)
            {
                MessageBox.Show("User not found.");
                return;
            }
            
                // Load user information into the controls
                personCard1.LoadPersonInfo(User.PersonInfo);
            
            lblUserID.Text = User.UserID.ToString();
            lblUsername.Text = User.UserName;               
            lblIsActive.Text = User.IsActive ? "Yes" : "No";

        }

        
    }
}
