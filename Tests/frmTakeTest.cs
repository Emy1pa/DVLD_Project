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

namespace DVLD_PresentationLayer.Tests
{
    public partial class frmTakeTest : Form
    {
        int _TestAppointmentID = -1;
        int _TestTypeID = 1;
        clsTestAppointment _Appointment;

        public frmTakeTest(int TestAppointmentID, int TestTypeID)
        {
            InitializeComponent();
            _TestAppointmentID = TestAppointmentID;
            _TestTypeID = TestTypeID;
        }

        private void _LoadTestInfo()
        {
            // 1) Le rendez-vous
            _Appointment = clsTestAppointment.Find(_TestAppointmentID);

            if (_Appointment == null)
            {
                MessageBox.Show("Appointment not found.");
                btnSave.Enabled = false;
                return;
            }

            // 2) La demande → la classe → la personne (comme dans frmScheduleTest)
            clsLocalDrivingLicenseApplication LocalApp =
                clsLocalDrivingLicenseApplication.FindByID(_Appointment.LocalDrivingLicenseApplicationID);

            if (LocalApp == null)
            {
                MessageBox.Show("Local Driving License Application not found.");
                btnSave.Enabled = false;
                return;
            }

            clsLicenseClasses License = clsLicenseClasses.Find(LocalApp.LicenseClassID);
            clsApplication Application = clsApplication.Find(LocalApp.ApplicationID);
            clsPerson Person = (Application != null) ? clsPerson.Find(Application.ApplicantPersonID) : null;
            clsTestTypes TestType = clsTestTypes.Find(_TestTypeID);

            // 3) Affichage
            lblDrivingLicenseApplicationID.Text = LocalApp.LocalDrivingLicenseApplicationID.ToString();
            lblDClass.Text = (License != null) ? License.ClassName : "Unknown";
            lblName.Text = (Person != null)
                ? Person.FirstName + " " + Person.SecondName + " " +
                  Person.ThirdName + " " + Person.LastName
                : "Unknown";
            lblTrial.Text = clsLocalDrivingLicenseApplication
                .GetTrialsCount(LocalApp.LocalDrivingLicenseApplicationID, _TestTypeID).ToString();
            lblDate.Text = _Appointment.AppointmentDate.ToShortDateString();
            lblFees.Text = _Appointment.PaidFees.ToString("0");
            lblTestID.Text = "Not Taken Yet";

            if (TestType != null)
                groupBox1.Text = TestType.TestTypeTitle;

            // 4) Valeurs par défaut
            rbPass.Checked = true;
            txtNotes.Text = "";

            // 5) Sécurité : si le rendez-vous est déjà fermé, on bloque
            if (_Appointment.IsLocked)
            {
                MessageBox.Show("This test was already taken.", "Locked",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                _DisableForm();
            }
        }

        private void _DisableForm()
        {
            btnSave.Enabled = false;
            rbPass.Enabled = false;
            rbFail.Enabled = false;
            txtNotes.Enabled = false;
        }

        private void frmTakeVisionTest_Load(object sender, EventArgs e)
        {
            _LoadTestInfo();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // 1) Confirmation : l'action est définitive
            if (MessageBox.Show("Are you sure you want to save? After that you cannot change the result.",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            // 2) D'abord : INSERT dans Tests
            clsTest Test = new clsTest();
            Test.TestAppointmentID = _TestAppointmentID;
            Test.TestResult = rbPass.Checked;          // true = Pass, false = Fail
            Test.Notes = txtNotes.Text.Trim();
            Test.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            if (!Test.Save())
            {
                MessageBox.Show("Error: Test result was not saved.");
                return;
            }

            // 3) Ensuite : fermer le rendez-vous (IsLocked = 1)
            _Appointment.IsLocked = true;

            if (!_Appointment.Save())                  // Mode Update → UPDATE
            {
                MessageBox.Show("Test saved, but the appointment could not be locked.");
                return;
            }

            // 4) Succès
            lblTestID.Text = Test.TestID.ToString();
            MessageBox.Show("Test result saved successfully.");
            _DisableForm();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
