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
    }
}
