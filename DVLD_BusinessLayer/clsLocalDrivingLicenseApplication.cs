using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsLocalDrivingLicenseApplication
    {
        public enum enMode { AddNew = 0, Update = 1 };

        public enMode Mode = enMode.AddNew;

        public int LocalDrivingLicenseApplicationID { get; set; }

        public int ApplicationID { get; set; }

        public int LicenseClassID { get; set; }


        // Constructor for AddNew
        public clsLocalDrivingLicenseApplication()
        {
            LocalDrivingLicenseApplicationID = -1;
            ApplicationID = -1;
            LicenseClassID = -1;

            Mode = enMode.AddNew;
        }


        // Constructor for Update
        private clsLocalDrivingLicenseApplication(
            int LocalDrivingLicenseApplicationID,
            int ApplicationID,
            int LicenseClassID)
        {
            this.LocalDrivingLicenseApplicationID =
                LocalDrivingLicenseApplicationID;

            this.ApplicationID = ApplicationID;

            this.LicenseClassID = LicenseClassID;

            Mode = enMode.Update;
        }


        // Find by ApplicationID
        public static clsLocalDrivingLicenseApplication FindByApplicationID(
            int ApplicationID)
        {
            int LocalDrivingLicenseApplicationID = -1;

            int LicenseClassID = -1;

            bool IsFound =
                clsLocalDrivingLicenseApplicationsData
                .GetLocalDrivingLicenseApplicationInfoByApplicationID(
                    ApplicationID,
                    ref LocalDrivingLicenseApplicationID,
                    ref LicenseClassID);

            if (IsFound)
            {
                return new clsLocalDrivingLicenseApplication(
                    LocalDrivingLicenseApplicationID,
                    ApplicationID,
                    LicenseClassID);
            }

            return null;
        }


        public static clsLocalDrivingLicenseApplication FindByID(
           int LocalDrivingLicenseApplicationID)
        {
            int ApplicationID = -1;

            int LicenseClassID = -1;

            bool IsFound =
                clsLocalDrivingLicenseApplicationsData
                .GetLocalDrivingApplicationByID(
                    LocalDrivingLicenseApplicationID,
                    ref ApplicationID,
                    ref LicenseClassID);

            if (IsFound)
            {
                return new clsLocalDrivingLicenseApplication(
                    LocalDrivingLicenseApplicationID,
                    ApplicationID,
                    LicenseClassID);
            }

            return null;
        }

        // AddNew
        private bool _AddNewLocalDrivingLicenseApplication()
        {
            LocalDrivingLicenseApplicationID =
                clsLocalDrivingLicenseApplicationsData
                .AddNewLocalDrivingLicenseApplication(
                    ApplicationID,
                    LicenseClassID);

            return LocalDrivingLicenseApplicationID != -1;
        }


        // Save
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:

                    if (_AddNewLocalDrivingLicenseApplication())
                    {
                        Mode = enMode.Update;
                        return true;
                    }

                    return false;

                case enMode.Update:

                    return false;
            }

            return false;
        }

        public static DataTable GetAllDrivingLicenseApplications()
        {
            return clsLocalDrivingLicenseApplicationsData.GetAllLocalDrivingLicenseApplicationInfo();
        }

        public static int GetALLLocalDrivingApplicationsCount()
        {
            return clsLocalDrivingLicenseApplicationsData.GetLocalDrivingLicenseApplicationsCount();
        }

        // Search by full name
        public static DataTable GetLocalDrivingApplicationByFullName(
            string FullName)
        {
            return clsLocalDrivingLicenseApplicationsData
                .GetLocalDrivingApplicationByFullName(FullName);
        }

        // Search by local driving application ID
        public static DataTable GetLocalDrivingApplicationByID(
            int LocalDrivingApplicationID)
        {
            return clsLocalDrivingLicenseApplicationsData
                .GetLocalDrivingApplicationByID(LocalDrivingApplicationID);
        }

        // Search by National Number
        public static DataTable GetLocalDrivingApplicationByNationalNumber(
            string NationalNo)
        {
            return clsLocalDrivingLicenseApplicationsData
                .GetLocalDrivingApplicationByNaionalNumber(NationalNo);
        }

        // Get new applications
        public static DataTable GetNewLocalDrivingLicenseApplications()
        {
            return clsLocalDrivingLicenseApplicationsData
                .GetNewLocalDrivingLicenseApplications();
        }

        // Get completed applications
        public static DataTable GetCompletedLocalDrivingLicenseApplications()
        {
            return clsLocalDrivingLicenseApplicationsData
                .GetCompletedLocalDrivingLicenseApplications();
        }

        // Get cancelled applications
        public static DataTable GetCancelledLocalDrivingLicenseApplications()
        {
            return clsLocalDrivingLicenseApplicationsData
                .GetCanceldLocalDrivingLicenseApplications();
        }


        public static bool CancelApplication(int ApplicationID)
        {
            return clsLocalDrivingLicenseApplicationsData.CancelLocalDrivingLicenseApplication(ApplicationID);
        }

        public static bool CompleteApplication(int ApplicationID)
        {
            return clsLocalDrivingLicenseApplicationsData.CompleteLocalDrivingLicenseApplication(ApplicationID);
        }

        public static int GetALLPassedTestsCount(int LocalDrivingID)
        {
            return clsLocalDrivingLicenseApplicationsData.GetPassedTestCount(LocalDrivingID);
        }

        public static int GetTrialsCount(int LocalDrivingID, int TestTypeID)
        {
            return clsLocalDrivingLicenseApplicationsData.GetTrialsCount(LocalDrivingID, TestTypeID);
        }
    }
}
