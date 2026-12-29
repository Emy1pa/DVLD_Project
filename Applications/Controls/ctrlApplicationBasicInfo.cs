using DVLD_BusinessLayer;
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

namespace DVLD_PresentationLayer.Applications.Controls
{
    public partial class ctrlApplicationBasicInfo : UserControl
    {
        private int _PersonID;
        public ctrlApplicationBasicInfo()
        {
            InitializeComponent();
        }

        public void LoadApplicationInfo(int LocalDrivingApplicationID)
        {

            clsLocalDrivingLicenseApplication LocalDrivingApplication = clsLocalDrivingLicenseApplication.FindByID(LocalDrivingApplicationID);

            if (LocalDrivingApplication == null)
            {
                MessageBox.Show("Local Driving License Application not found.");
                return;
            }

            clsApplication Application =
                clsApplication.Find(LocalDrivingApplication.ApplicationID);

            if (Application == null)
            {
                MessageBox.Show("Application not found.");
                return;
            }

            clsLicenseClasses License =
                clsLicenseClasses.Find(LocalDrivingApplication.LicenseClassID);

            if (License == null)
            {
                MessageBox.Show("License Class not found.");
                return;
            }

            clsApplicationTypes applicationType =
                clsApplicationTypes.Find(Application.ApplicationTypeID);

            if(applicationType == null)
            {
                MessageBox.Show("Application type is not found");
                return;
            }

            clsPerson Person =
                clsPerson.Find(Application.ApplicantPersonID);

            if (Person == null)
            {
                MessageBox.Show("Person is not found");
                return;
            }

            _PersonID = Application.ApplicantPersonID;

            clsUser User =
                clsUser.Find(Application.CreatedByUserID);

            if (User == null) {

                MessageBox.Show("User is not found");
                return;
            }



            // Application Information
            lblDrivingLicenseApplicationID.Text =
                LocalDrivingApplication.LocalDrivingLicenseApplicationID.ToString();

            lblAppliedLicense.Text = License.ClassName;

            lblApplicationBasicInfo.Text = Application.ApplicationID.ToString();

            lblStatus.Text = Application.ApplicationStatus == 1 ? "New" :
                             Application.ApplicationStatus == 2 ? "Cancelled" :
                             Application.ApplicationStatus == 3 ? "Completed" : "Unknown";

            lblFees.Text = Application.PaidFees.ToString("0");

            lblType.Text = applicationType != null
                ? applicationType.ApplicationTypeTitle : "Unknown";

            // Applicant Information
            lblApplicant.Text = Person != null
                ? Person.FirstName + " " + Person.SecondName + " " +
                  Person.ThirdName + " " + Person.LastName
                : "Unknown";

            // Dates
            //lblDate.Text = Application.ApplicationDate.ToShortDateString();

            lblStatusDate.Text = Application.LastStatusDate.ToShortDateString();

            // Passed Tests
            lblPassedTests.Text =
                $@"{clsLocalDrivingLicenseApplication.GetALLPassedTestsCount(
                    LocalDrivingApplication.LocalDrivingLicenseApplicationID).ToString()
                    }/3";

            // Created By
            lblCreatedBy.Text = User != null ? User.UserName : "Unknown";
        }

        

        private void lblViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmPersonDetails frm = new frmPersonDetails(_PersonID);
            frm.ShowDialog();
        }
    }
}
