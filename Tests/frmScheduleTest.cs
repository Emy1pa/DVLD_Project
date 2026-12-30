using DVLD_BusinessLayer;
using DVLD_PresentationLayer.Applications.Controls;
using DVLD_PresentationLayer.Global_Classes;
using DVLD_PresentationLayer.Properties;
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
    public partial class frmScheduleTest : Form
    {
        enum enMode { AddNew = 0, Update = 1};
        enMode _Mode = enMode.AddNew;

        int _LocalAppID = 0, _TestTypeID = 0;
        int _TestAppointmentID = -1;
        clsTestAppointment _Appointment;

        int _ApplicantPersonID = -1;
        int _Trials = 0;
        decimal _TestFees = 0;
        decimal _RetakeFees = 0;
        public frmScheduleTest(int LocalDrivingLicenseAppID, int TestTypeID, int TestAppointmentID = -1)
        {
            InitializeComponent();
            _LocalAppID = LocalDrivingLicenseAppID;
            _TestTypeID = TestTypeID;
            _TestAppointmentID = TestAppointmentID;

            _Mode = (TestAppointmentID == -1) ? enMode.AddNew : enMode.Update;
            
        }

        public void _LoadTestTypeImage()
        {
            switch (_TestTypeID)
            {
                case 1:
                    pictureBox2.Image = Resources.Vision_512;
                    break;

                case 2:
                    pictureBox2.Image = Resources.Written_Test_512;
                    break;

                case 3:
                    pictureBox2.Image = Resources.driving_test_512;
                    break;
            }
        }

        public void LoadApplicationInfo()
        {
            clsLocalDrivingLicenseApplication LocalDrivingApplication = clsLocalDrivingLicenseApplication.FindByID(_LocalAppID);

            if (LocalDrivingApplication == null)
            {
                MessageBox.Show("Local Driving License Application not found.");
                return;
            }

            clsLicenseClasses License =
                clsLicenseClasses.Find(LocalDrivingApplication.LicenseClassID);

            if (License == null)
            {
                MessageBox.Show("License Class not found.");
                return;
            }

            clsApplication Application =
                clsApplication.Find(LocalDrivingApplication.ApplicationID);

            if (Application == null)
            {
                MessageBox.Show("Application not found.");
                return;
            }

            _ApplicantPersonID = Application.ApplicantPersonID;

            clsPerson Person =
                 clsPerson.Find(Application.ApplicantPersonID);

            if (Person == null)
            {
                MessageBox.Show("Person is not found.");
                return;
            }

            clsTestTypes TestType = clsTestTypes.Find(_TestTypeID);

            if (TestType == null)
            {
                MessageBox.Show("Test Type not found.");
                return;
            }

            groupBox1.Text = TestType.TestTypeTitle;

            int Trials = clsLocalDrivingLicenseApplication.GetTrialsCount(_LocalAppID, _TestTypeID);

            _TestFees = TestType.TestTypeFees;
            _Trials = Trials;

            lblDrivingLicenseApplicationID.Text = LocalDrivingApplication.LocalDrivingLicenseApplicationID.ToString();

            lblDClass.Text = License.ClassName;

            lblName.Text = Person != null
                ? Person.FirstName + " " + Person.SecondName + " " +
                  Person.ThirdName + " " + Person.LastName
                : "Unknown";

            lblTrial.Text = Trials.ToString();
            lblFees.Text = TestType.TestTypeFees.ToString("0");

            // ★ ===== À partir d'ici, ça dépend du mode =====
            if (_Mode == enMode.AddNew)
            {
                _Appointment = new clsTestAppointment();

                dtpDate.MinDate = DateTime.Today;
                dtpDate.Value = DateTime.Now;

                decimal RetakeFees = 0;

                if (Trials > 0)
                {
                    clsApplicationTypes RetakeType = clsApplicationTypes.Find(8);
                    if (RetakeType != null)
                        RetakeFees = RetakeType.ApplicationFees;

                    gbRetakeTest.Enabled = true;
                    lblSheduleTest.Text = "Schedule Retake Test";
                }
                else
                {
                    gbRetakeTest.Enabled = false;
                }

                _RetakeFees = RetakeFees;
                lblAppFees.Text = RetakeFees.ToString("0");
                lblTestAppID.Text = "N/A";
                lblTotalFees.Text = (TestType.TestTypeFees + RetakeFees).ToString("0");
            }
            else   // ===== Mode Update =====
            {
                _Appointment = clsTestAppointment.Find(_TestAppointmentID);

                if (_Appointment == null)
                {
                    MessageBox.Show("Appointment is not found.");
                    btnSave.Enabled = false;
                    return;
                }

                // Si la date du rendez-vous est déjà passée, MinDate ne doit pas la bloquer
                dtpDate.MinDate = (_Appointment.AppointmentDate < DateTime.Today)
                    ? _Appointment.AppointmentDate
                    : DateTime.Today;
                dtpDate.Value = _Appointment.AppointmentDate;

                lblFees.Text = _Appointment.PaidFees.ToString("0");

                // Le Retake : on regarde le rendez-vous lui-même, pas Trials
                decimal RetakeFees = 0;

                if (_Appointment.RetakeTestApplicationID != -1)
                {
                    clsApplication RetakeApp = clsApplication.Find(_Appointment.RetakeTestApplicationID);
                    if (RetakeApp != null)
                        RetakeFees = RetakeApp.PaidFees;

                    gbRetakeTest.Enabled = true;
                    lblTestAppID.Text = _Appointment.RetakeTestApplicationID.ToString();
                    lblSheduleTest.Text = "Schedule Retake Test";
                }
                else
                {
                    gbRetakeTest.Enabled = false;
                    lblTestAppID.Text = "N/A";
                }

                lblAppFees.Text = RetakeFees.ToString("0");
                lblTotalFees.Text = (_Appointment.PaidFees + RetakeFees).ToString("0");

                // Rendez-vous fermé (test déjà passé) → plus de modification
                if (_Appointment.IsLocked)
                {
                    //MessageBox.Show("This appointment is locked: the person already took this test.",
                    //    "Locked", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dtpDate.Enabled = false;
                    btnSave.Enabled = false;
                    lblSheduleTest.Text = "Schedule Retake Test";
                    lblRetakeTestMessage.Visible = true;
                    lblRetakeTestMessage.Text = "Person Already sat for the test, appointment locked";
                }
            }


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
              this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_Mode == enMode.AddNew && _Trials > 0)
            {
                clsApplication RetakeApp = new clsApplication();
                RetakeApp.ApplicantPersonID = _ApplicantPersonID;
                RetakeApp.ApplicationDate = DateTime.Now;
                RetakeApp.ApplicationTypeID = 8;
                RetakeApp.ApplicationStatus = (byte)clsApplication.enApplicationStatus.Completed;
                RetakeApp.LastStatusDate = DateTime.Now;
                RetakeApp.PaidFees = _RetakeFees;
                RetakeApp.CreatedByUserID = clsGlobal.CurrentUser.UserID;

                if (!RetakeApp.Save())
                {
                    MessageBox.Show("Error: Retake application was not saved.");
                    return;
                }

                _Appointment.RetakeTestApplicationID = RetakeApp.ApplicationID;
                lblTestAppID.Text = RetakeApp.ApplicationID.ToString();
            }

            // ★ En AddNew on remplit tout ; en Update on change seulement la date
            if (_Mode == enMode.AddNew)
            {
                _Appointment.TestTypeID = _TestTypeID;
                _Appointment.LocalDrivingLicenseApplicationID = _LocalAppID;
                _Appointment.PaidFees = _TestFees;
                _Appointment.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                _Appointment.IsLocked = false;
            }

            _Appointment.AppointmentDate = dtpDate.Value;

            // Save() fait INSERT ou UPDATE tout seul, grâce au Mode de clsTestAppointment
            if (_Appointment.Save())
            {
                MessageBox.Show("Appointment saved successfully.");

                // Après un ajout réussi, le formulaire passe en mode Update
                _Mode = enMode.Update;
            }
            else
            {
                MessageBox.Show("Error: Appointment was not saved.");
            }
        }

        private void frmScheduleTest_Load(object sender, EventArgs e)
        {
            _LoadTestTypeImage();
            LoadApplicationInfo();
        }
    }
}
