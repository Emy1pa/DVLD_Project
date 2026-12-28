using DVLD_BusinessLayer;
using DVLD_PresentationLayer.Applications.Controls;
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
        int _LocalAppID = 0, _TestTypeID = 0;
        public frmScheduleTest(int LocalDrivingLicenseAppID, int TestTypeID)
        {
            InitializeComponent();
            _LocalAppID = LocalDrivingLicenseAppID;
            _TestTypeID = TestTypeID;
            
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

            clsPerson Person =
                 clsPerson.Find(Application.ApplicantPersonID);

            clsTestTypes TestType = clsTestTypes.Find(_TestTypeID);

            if (TestType == null)
            {
                MessageBox.Show("Test Type not found.");
                return;
            }

            int Trials = clsLocalDrivingLicenseApplication.GetTrialsCount(_LocalAppID, _TestTypeID);

            lblDrivingLicenseApplicationID.Text = LocalDrivingApplication.LocalDrivingLicenseApplicationID.ToString();

            lblDClass.Text = License.ClassName;

            lblName.Text = Person != null
                ? Person.FirstName + " " + Person.SecondName + " " +
                  Person.ThirdName + " " + Person.LastName
                : "Unknown";

            lblTrial.Text = Trials.ToString();
            dtpDate.MinDate = DateTime.Today;
            dtpDate.Value = DateTime.Now;

            lblFees.Text = TestType.TestTypeFees.ToString("0");

            decimal RetakeFees = 0;

            if (Trials > 0) {
                clsApplicationTypes RetakeType = clsApplicationTypes.Find(8);

                if (RetakeType != null) 
                    RetakeFees = RetakeType.ApplicationFees;

                gbRetakeTest.Enabled = true;
                
               
            }

            else
            {
                gbRetakeTest.Enabled = false;
            }

            lblAppFees.Text = RetakeFees.ToString("0");
            lblTestAppID.Text = "N/A";
            lblTotalFees.Text = (TestType.TestTypeFees + RetakeFees).ToString("0");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmScheduleTest_Load(object sender, EventArgs e)
        {
            LoadApplicationInfo();
        }
    }
}
