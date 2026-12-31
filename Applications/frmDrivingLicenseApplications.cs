using DVLD_BusinessLayer;
using DVLD_PresentationLayer.Licenses.Local_Licenses;
using DVLD_PresentationLayer.Tests.Test_Types;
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
    public partial class frmDrivingLicenseApplications : Form
    {
        public frmDrivingLicenseApplications()
        {
            InitializeComponent();
        }

        private void _RefreshLocalDrivingLicenseApplicationsList()
        {
            dgvDrivingApplications.DataSource = clsLocalDrivingLicenseApplication.GetAllDrivingLicenseApplications();
            lblDrivingApplicationsRecords.Text = dgvDrivingApplications.Rows.Count.ToString();
        }

        private void _GetLocalDrivingLicenseApplicationsCount()
        {
            int localApplicationsCount = clsLocalDrivingLicenseApplication.GetALLLocalDrivingApplicationsCount();
            lblDrivingApplicationsRecords.Text = localApplicationsCount.ToString();
        }

        private void frmDrivingLicenseApplications_Load(object sender, EventArgs e)
        {
            _RefreshLocalDrivingLicenseApplicationsList();
            _GetLocalDrivingLicenseApplicationsCount();
            cbDrivingLicenseApplications.SelectedIndex = 0;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbDrivingLicenseApplications_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isNone = cbDrivingLicenseApplications.Text == "None";
            bool isStatus = cbDrivingLicenseApplications.Text == "Status";

            txtFilter.Visible = !isNone && !isStatus;
            cbxStatus.Visible = isStatus;
            cbxStatus.Enabled = isStatus;

            txtFilter.Clear();
            if (isStatus)
                cbxStatus.SelectedIndex = 0;

            _RefreshLocalDrivingLicenseApplicationsList();

            if (txtFilter.Visible)
                txtFilter.Focus();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFilter.Text))
            {
                _RefreshLocalDrivingLicenseApplicationsList();
                return;
            }

            switch (cbDrivingLicenseApplications.SelectedIndex)
            {

                case 1:
                    dgvDrivingApplications.DataSource = clsLocalDrivingLicenseApplication.GetLocalDrivingApplicationByID(int.TryParse(txtFilter.Text, out int LocalID) ? LocalID : -1);
                    break;
                case 2:
                    dgvDrivingApplications.DataSource = clsLocalDrivingLicenseApplication.GetLocalDrivingApplicationByNationalNumber(txtFilter.Text);
                    //_ShowSinglePerson(clsPerson.FindByNationalNo(txtFilter.Text));
                    break;
                case 3:
                    dgvDrivingApplications.DataSource = clsLocalDrivingLicenseApplication.GetLocalDrivingApplicationByFullName(txtFilter.Text);
                    break;

            }
        }

        private void cbxStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxStatus.SelectedIndex == 0)
            {
                _RefreshLocalDrivingLicenseApplicationsList();
            }
            else if (cbxStatus.SelectedIndex == 1)
            {
                dgvDrivingApplications.DataSource = clsLocalDrivingLicenseApplication.GetNewLocalDrivingLicenseApplications();
            }
            else if (cbxStatus.SelectedIndex == 2)
            {
                dgvDrivingApplications.DataSource = clsLocalDrivingLicenseApplication.GetCancelledLocalDrivingLicenseApplications();
            }
            else if (cbxStatus.SelectedIndex == 3)
            {
                dgvDrivingApplications.DataSource = clsLocalDrivingLicenseApplication.GetCompletedLocalDrivingLicenseApplications();
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            frmNewLocalDrivingLicense frmNewLocalLicense = new frmNewLocalDrivingLicense(-1);
            frmNewLocalLicense.ShowDialog();
            _RefreshLocalDrivingLicenseApplicationsList();
        }

        private void ctxLocalDriving_Opening(object sender, CancelEventArgs e)
        {
            if (dgvDrivingApplications.CurrentRow == null)
            {
                e.Cancel = true;
            }

            int LocalAppID = (int)dgvDrivingApplications.CurrentRow.Cells[0].Value;

            // Combien de tests a-t-il réussis ? (0, 1, 2 ou 3)
            int PassedTests = clsLocalDrivingLicenseApplication.GetALLPassedTestsCount(LocalAppID);
            
            // Chaque menu est activé seulement si c'est SON tour
            scheduleVisionTestToolStripMenuItem.Enabled = (PassedTests == 0);
            scheduleWrittenTestToolStripMenuItem.Enabled = (PassedTests == 1);
            scheduleStreetTestToolStripMenuItem.Enabled = (PassedTests == 2);

            issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = (PassedTests == 3);

            // Les 3 tests sont réussis : tout le sous-menu est désactivé
            scheduleTestsToolStripMenuItem.Enabled = (PassedTests < 3);

            // ★ La demande n'est plus "New" (Cancelled ou Completed) : pas de tests
            string Status = dgvDrivingApplications.CurrentRow.Cells["Status"].Value.ToString();


            if (Status != "New")
                scheduleTestsToolStripMenuItem.Enabled = false;

            issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = (PassedTests == 3 && Status == "New");

            // Show License : seulement si le permis a été délivré (demande Completed)
            showLicenseToolStripMenuItem.Enabled = (Status == "Completed");
        }

        private void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(dgvDrivingApplications.CurrentRow == null)
                return;
            int ApplicationID = Convert.ToInt32(dgvDrivingApplications.CurrentRow.Cells["ApplicationID"].Value);

        if (MessageBox.Show(
        "Are you sure you want to cancel this application?",
        "Confirm Cancellation",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (clsLocalDrivingLicenseApplication.CancelApplication(ApplicationID))
                {
                    MessageBox.Show(
                        "Application cancelled successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Application cancellation failed.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                _RefreshLocalDrivingLicenseApplicationsList();
            }
        }

        private void _ShowTestAppointments(int TestTypeID)
        {
            int LocalAppID = (int)dgvDrivingApplications.CurrentRow.Cells[0].Value;

            frmTestAppointments frm = new frmTestAppointments(LocalAppID, TestTypeID);
            frm.ShowDialog();
        }

        private void scheduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ShowTestAppointments(1);
            _RefreshLocalDrivingLicenseApplicationsList();
        }

        private void scheduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ShowTestAppointments(2);
            _RefreshLocalDrivingLicenseApplicationsList();

        }

        private void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ShowTestAppointments(3);
            _RefreshLocalDrivingLicenseApplicationsList();

        }

        private void issueDrivingLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmIssueDrivingLicense issueDrivingLicense = new frmIssueDrivingLicense((int)dgvDrivingApplications.CurrentRow.Cells[0].Value);
            issueDrivingLicense.ShowDialog();
            _RefreshLocalDrivingLicenseApplicationsList();
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvDrivingApplications.CurrentRow == null)
                return;

            int LocalAppID = (int)dgvDrivingApplications.CurrentRow.Cells[0].Value;

            // LocalAppID → ApplicationID → LicenseID
            clsLocalDrivingLicenseApplication LocalApp = clsLocalDrivingLicenseApplication.FindByID(LocalAppID);

            if (LocalApp == null)
                return;

            int LicenseID = clsLicense.GetLicenseIDByApplicationID(LocalApp.ApplicationID);

            if (LicenseID == -1)
            {
                MessageBox.Show("No license was issued for this application.", "Not found",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
            frm.ShowDialog();
        }
    }
}
