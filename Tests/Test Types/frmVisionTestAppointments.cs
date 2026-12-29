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
        int _TestTypeID = 1;
        public frmVisionTestAppointments(int LocalDrivingAppID)
        {
            InitializeComponent();
            _LocalDrivingApplicationID = LocalDrivingAppID;
        }

        private void _RefreshAppointmentsList()
        {
            DataTable dt = clsTestAppointment.GetApplicationTestAppointmentsPerTestType(_LocalDrivingApplicationID, _TestTypeID);
            dgvAllAppointments.DataSource = dt;
            lblDrivingApplicationsRecords.Text = dt.Rows.Count.ToString();
        }


        private void frmVisionTestAppointments_Load(object sender, EventArgs e)
        {
            ctrlApplicationBasicInfo1.LoadApplicationInfo(_LocalDrivingApplicationID);
            _RefreshAppointmentsList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

            if(clsTestAppointment.HasActiveAppointment(_LocalDrivingApplicationID, _TestTypeID))
            {
                MessageBox.Show("This person already has an active appointment for this test.",
                "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmScheduleTest ScheduleTest = new frmScheduleTest(_LocalDrivingApplicationID, _TestTypeID);
            ScheduleTest.ShowDialog();

            _RefreshAppointmentsList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvAllAppointments.CurrentRow == null)
                return;

            int TestAppointmentID = (int)dgvAllAppointments.CurrentRow.Cells[0].Value;

            frmScheduleTest ScheduleTest = new frmScheduleTest(_LocalDrivingApplicationID, _TestTypeID, TestAppointmentID);
            ScheduleTest.ShowDialog();

            _RefreshAppointmentsList();      // pour voir la nouvelle date dans le tableau
        
         }
    }
}
