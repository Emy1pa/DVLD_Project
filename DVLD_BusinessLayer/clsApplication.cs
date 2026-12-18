using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsApplication
    { 
            public enum enApplicationStatus
            {
                New = 1,
                Cancelled = 2,
                Completed = 3
            }

            public enum enMode
            {
                AddNew = 0,
                Update = 1
            }

            public enMode Mode = enMode.AddNew;

            public int ApplicationID { get; set; }
            public int ApplicantPersonID { get; set; }
            public DateTime ApplicationDate { get; set; }
            public int ApplicationTypeID { get; set; }
            public byte ApplicationStatus { get; set; }
            public DateTime LastStatusDate { get; set; }
            public decimal PaidFees { get; set; }
            public int CreatedByUserID { get; set; }

            public clsApplication()
            {
                ApplicationID = -1;
                ApplicantPersonID = -1;
                ApplicationDate = DateTime.Now;
                ApplicationTypeID = -1;
                ApplicationStatus = (byte)enApplicationStatus.New;
                LastStatusDate = DateTime.Now;
                PaidFees = 0;
                CreatedByUserID = -1;

                Mode = enMode.AddNew;
            }

            private clsApplication(
                int ApplicationID,
                int ApplicantPersonID,
                DateTime ApplicationDate,
                int ApplicationTypeID,
                byte ApplicationStatus,
                DateTime LastStatusDate,
                decimal PaidFees,
                int CreatedByUserID)
            {
                this.ApplicationID = ApplicationID;
                this.ApplicantPersonID = ApplicantPersonID;
                this.ApplicationDate = ApplicationDate;
                this.ApplicationTypeID = ApplicationTypeID;
                this.ApplicationStatus = ApplicationStatus;
                this.LastStatusDate = LastStatusDate;
                this.PaidFees = PaidFees;
                this.CreatedByUserID = CreatedByUserID;

                Mode = enMode.Update;
            }

            private bool _AddNewApplication()
            {
                this.ApplicationID = clsApplicationData.AddNewApplication(
                    ApplicantPersonID,
                    ApplicationDate,
                    ApplicationTypeID,
                    ApplicationStatus,
                    LastStatusDate,
                    PaidFees,
                    CreatedByUserID
                );

                return this.ApplicationID != -1;
            }

            public bool Save()
            {
                switch (Mode)
                {
                    case enMode.AddNew:
                        if (_AddNewApplication())
                        {
                            Mode = enMode.Update;
                            return true;
                        }
                        return false;

                    default:
                        return false;
                }
            }

            public static clsApplication Find(int ID) {
            int ApplicantPersonID = -1, ApplicationTypeID = -1, CreatedByUserID = -1;
            DateTime ApplicationDate = DateTime.Now, LastStatusDate = DateTime.Now;
            byte ApplicationStatus = (byte)enApplicationStatus.New;
            decimal PaidFees = 0;

            if (clsApplicationData.GetApplicationInfoByID(ID, ref ApplicantPersonID, ref ApplicationDate, ref ApplicationTypeID, ref ApplicationStatus, ref LastStatusDate,
            ref PaidFees, ref CreatedByUserID))
            {
                return new clsApplication(ID, ApplicantPersonID, ApplicationDate, ApplicationTypeID, ApplicationStatus, LastStatusDate,
                    PaidFees, CreatedByUserID);
            }
            else
            {
                return null;
            }
        }

        public static bool DoesPersonHaveActiveApplication(int PersonID, int LicenseClassID)
        {
            return clsApplicationData.DoesPersonHaveActiveApplication(PersonID, LicenseClassID);
        }

    }
}
