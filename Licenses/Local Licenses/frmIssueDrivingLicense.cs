using DVLD_BusinessLayer;
using DVLD_PresentationLayer.Global_Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer.Licenses.Local_Licenses
{
    public partial class frmIssueDrivingLicense : Form
    {
        int _LocalAppID = 0;
        clsLocalDrivingLicenseApplication _LocalApp;
        public frmIssueDrivingLicense(int LocalAppID)
        {
            InitializeComponent();
            _LocalAppID = LocalAppID;
        }

        private void frmIssueDrivingLicense_Load(object sender, EventArgs e)
        {
            ctrlApplicationBasicInfo1.LoadApplicationInfo(_LocalAppID);

            _LocalApp = clsLocalDrivingLicenseApplication.FindByID(_LocalAppID);

            if (_LocalApp == null)
            {
                MessageBox.Show("Application was not found.");
                btnIssue.Enabled = false;
                return;
            }

            // ① Les 3 tests doivent être réussis
            if (clsLocalDrivingLicenseApplication.GetALLPassedTestsCount(_LocalAppID) < 3)
            {
                MessageBox.Show("The person must pass all the tests first.", "Not allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssue.Enabled = false;
                return;
            }

            // ② Pas de deuxième permis pour la même demande
            int LicenseID = clsLicense.GetLicenseIDByApplicationID(_LocalApp.ApplicationID);
            if (LicenseID != -1)
            {
                MessageBox.Show("A license was already issued for this application. License ID = "
                    + LicenseID, "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssue.Enabled = false;
                return;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            clsApplication Application = clsApplication.Find(_LocalApp.ApplicationID);
            clsLicenseClasses LicenseClass = clsLicenseClasses.Find(_LocalApp.LicenseClassID);

            if (Application == null || LicenseClass == null)
            {
                MessageBox.Show("Application or license class not found.");
                return;
            }

            // ===== ① Trouver ou créer le conducteur =====
            clsDriver Driver = clsDriver.FindByPersonID(Application.ApplicantPersonID);

            if (Driver == null)        // première fois : on le crée
            {
                Driver = new clsDriver();
                Driver.PersonID = Application.ApplicantPersonID;
                Driver.CreatedByUserID = clsGlobal.CurrentUser.UserID;

                if (!Driver.Save())
                {
                    MessageBox.Show("Error: Driver was not saved.");
                    return;
                }
            }
            // ===== ② Créer le permis =====
            clsLicense License = new clsLicense();
            License.ApplicationID = _LocalApp.ApplicationID;
            License.DriverID = Driver.DriverID;
            License.LicenseClass = _LocalApp.LicenseClassID;
            License.IssueDate = DateTime.Now;
            License.ExpirationDate = DateTime.Now.AddYears(LicenseClass.DefaultValidityLength);
            License.Notes = txtNotes.Text.Trim();
            License.PaidFees = (decimal)LicenseClass.ClassFees;
            License.IsActive = true;
            License.IssueReason = clsLicense.enIssueReason.FirstTime;
            License.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            if (!License.Save())
            {
                MessageBox.Show("Error: License was not issued.");
                return;
            }

            // ===== ③ Marquer la demande comme Completed =====
            clsLocalDrivingLicenseApplication.CompleteApplication(_LocalApp.ApplicationID);

            MessageBox.Show("License issued successfully. License ID = " + License.LicenseID,
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnIssue.Enabled = false;
            txtNotes.Enabled = false;

        }
    }
}
