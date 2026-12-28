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

namespace DVLD_PresentationLayer.Tests.Test_Types
{
    public partial class frmVisionTestAppointments : Form
    {
        int  _LocalDrivingApplicationID;
        public frmVisionTestAppointments(int LocalDrivingAppID)
        {
            InitializeComponent();
            _LocalDrivingApplicationID = LocalDrivingAppID;
        }

        private void frmVisionTestAppointments_Load(object sender, EventArgs e)
        {
            ctrlApplicationBasicInfo1.LoadApplicationInfo(_LocalDrivingApplicationID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            frmScheduleTest ScheduleTest = new frmScheduleTest(_LocalDrivingApplicationID, 1);
            ScheduleTest.ShowDialog();
        }
    }
}
