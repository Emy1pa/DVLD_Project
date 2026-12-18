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
using TheArtOfDevHtmlRenderer.Adapters;

namespace DVLD_PresentationLayer
{
    public partial class frmNewLocalDrivingLicense : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;

        int _ApplicationID;
        clsApplication _Application;
        clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;


        public frmNewLocalDrivingLicense(int ApplicationID)
        {
            InitializeComponent();

            _ApplicationID = ApplicationID;

            if (_ApplicationID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;
        }

        private void _FillLicenseClassesInComboBox()
        {
            DataTable dtLicenseClasses = clsLicenseClasses.GetAllLicensesClasses();

            foreach (DataRow row in dtLicenseClasses.Rows)
            {
                cbLicenseClasses.Items.Add(row["ClassName"]);
            }

        }



        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_Mode == enMode.Update)
            {
                tabControl1.SelectedTab = tabPage2;
                return;
            }

            int PersonID = personCard_Filter1.SelectedPersonID;

            if (PersonID == -1)
            {
                MessageBox.Show("Please select a person to continue.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (clsUser.IsUserExistForPersonID(PersonID))
            {
                tabControl1.SelectedTab = tabPage2;
               // MessageBox.Show("A user already exists for the selected person.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //return;
            }
            
        }

        private void _LoadData()
        {
            if (_Mode == enMode.AddNew)
            {
                lblLocalDrivingLicense.Text = "New Local Driving License Application ";

                lblTodayDate.Text = DateTime.Now.ToString("dd/MM/yyyy");

                lblCreatedUser.Text = clsGlobal.CurrentUser.UserName;

                _FillLicenseClassesInComboBox();

                cbLicenseClasses.SelectedIndex = 0;

                lblLicenseFees.Text = lblLicenseFees.Tag.ToString();

                _Application = new clsApplication();
                _LocalDrivingLicenseApplication = new clsLocalDrivingLicenseApplication();
                return;
            }

            _Application = clsApplication.Find(_ApplicationID);
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByApplicationID(_ApplicationID);

            if (_LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show("Local Driving License Application not found.");
                this.Close();
                return;
            }

            _FillLicenseClassesInComboBox();
            for (int i = 0; i < cbLicenseClasses.Items.Count; i++) {

                clsLicenseClasses LicenseClass = clsLicenseClasses.FindByClasseName(cbLicenseClasses.Items[i].ToString());
                if(LicenseClass.ID == _LocalDrivingLicenseApplication.LicenseClassID)
                {
                    cbLicenseClasses.SelectedIndex = i;
                    break;
                }
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmNewLocalDrivingLicense_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void tabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPage == tabPage2 && _Mode == enMode.AddNew)
            {
                if (personCard_Filter1.SelectedPersonID == -1)
                {
                    MessageBox.Show("Please select a person to continue.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    e.Cancel = true;
                }
                else if (clsUser.IsUserExistForPersonID(personCard_Filter1.SelectedPersonID))
                {
                    //MessageBox.Show("A user already exists for the selected person.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    e.Cancel = false;
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
           

            int ClassLicenseID = clsLicenseClasses.FindByClasseName(cbLicenseClasses.Text).ID;


            _Application.ApplicationDate = Convert.ToDateTime(lblTodayDate.Text);
            _Application.ApplicationTypeID = 1;
            _Application.ApplicantPersonID = personCard_Filter1.SelectedPersonID;
            _Application.PaidFees = Convert.ToDecimal(lblLicenseFees.Text);
            _Application.CreatedByUserID = clsGlobal.CurrentUser.UserID;


            if (_Mode == enMode.AddNew && clsApplication.DoesPersonHaveActiveApplication(_Application.ApplicantPersonID, ClassLicenseID))
            {
                MessageBox.Show(
                 "This person already has an active application for the selected license class.",
                 "Duplicate Application",
                 MessageBoxButtons.OK,
                 MessageBoxIcon.Warning
                );

                return;
            }


            if (_Application.Save())
            {
                if (_Mode == enMode.AddNew) {
                    _LocalDrivingLicenseApplication.ApplicationID = _Application.ApplicationID;
                    _LocalDrivingLicenseApplication.LicenseClassID = ClassLicenseID;

                    if (!_LocalDrivingLicenseApplication.Save()) {
                        MessageBox.Show(
                       "Application saved, but Local Driving License Application was not saved.",
                       "Error",
                       MessageBoxButtons.OK,
                       MessageBoxIcon.Error);

                        return;
                    }
                }
                MessageBox.Show("Data Saved Successfully.");

                _Mode = enMode.Update;
                lblLocalDrivingLicense.Text = "Edit Local Driving License Application";
                lblApplicationID.Text = _Application.ApplicationID.ToString();

                

            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.");

        }

        
    }
}
