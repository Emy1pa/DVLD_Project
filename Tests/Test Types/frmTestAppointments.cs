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
    public partial class frmTestAppointments : Form
    {
        int  _LocalDrivingApplicationID;
        int _TestTypeID = 1;

        public frmTestAppointments(int LocalDrivingAppID)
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

            if (clsTest.DoesPassTestType(_LocalDrivingApplicationID, _TestTypeID))
            {
                MessageBox.Show("This person already passed this test.", "Not allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (clsTestAppointment.HasActiveAppointment(_LocalDrivingApplicationID, _TestTypeID))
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
        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvAllAppointments.CurrentRow == null)
                return;

            int TestAppointmentID = (int)dgvAllAppointments.CurrentRow.Cells[0].Value;

            // Un rendez-vous fermé ne se passe pas une 2e fois
            clsTestAppointment Appointment = clsTestAppointment.Find(TestAppointmentID);

            if (Appointment == null)
            {
                MessageBox.Show("Appointment not found.");
                return;
            }

            if (Appointment.IsLocked)
            {
                MessageBox.Show("This test was already taken.", "Not allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmTakeTest TakeTest = new frmTakeTest(TestAppointmentID, _TestTypeID);
            TakeTest.ShowDialog();

            // Après fermeture : rafraîchir le tableau et "Passed Tests"
            _RefreshAppointmentsList();
            ctrlApplicationBasicInfo1.LoadApplicationInfo(_LocalDrivingApplicationID);
        }
    }
}
