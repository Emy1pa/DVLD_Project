using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsTestAppointment
    {
            public enum enMode { AddNew = 0, Update = 1 };
            public enMode Mode = enMode.AddNew;

            public int TestAppointmentID { get; set; }
            public int TestTypeID { get; set; }
            public int LocalDrivingLicenseApplicationID { get; set; }
            public DateTime AppointmentDate { get; set; }
            public decimal PaidFees { get; set; }
            public int CreatedByUserID { get; set; }
            public bool IsLocked { get; set; }
            public int RetakeTestApplicationID { get; set; }   // -1 = pas de Retake

            // Constructeur AddNew
            public clsTestAppointment()
            {
                TestAppointmentID = -1;
                TestTypeID = -1;
                LocalDrivingLicenseApplicationID = -1;
                AppointmentDate = DateTime.Now;
                PaidFees = 0;
                CreatedByUserID = -1;
                IsLocked = false;
                RetakeTestApplicationID = -1;

                Mode = enMode.AddNew;
            }

            // Constructeur Update (utilisé par Find)
            private clsTestAppointment(int TestAppointmentID, int TestTypeID,
                int LocalDrivingLicenseApplicationID, DateTime AppointmentDate,
                decimal PaidFees, int CreatedByUserID, bool IsLocked, int RetakeTestApplicationID)
            {
                this.TestAppointmentID = TestAppointmentID;
                this.TestTypeID = TestTypeID;
                this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
                this.AppointmentDate = AppointmentDate;
                this.PaidFees = PaidFees;
                this.CreatedByUserID = CreatedByUserID;
                this.IsLocked = IsLocked;
                this.RetakeTestApplicationID = RetakeTestApplicationID;

                Mode = enMode.Update;
            }

            public static clsTestAppointment Find(int TestAppointmentID)
            {
                int TestTypeID = -1, LocalDrivingLicenseApplicationID = -1,
                    CreatedByUserID = -1, RetakeTestApplicationID = -1;
                DateTime AppointmentDate = DateTime.Now;
                decimal PaidFees = 0;
                bool IsLocked = false;

                if (clsTestAppointmentsData.GetTestAppointmentInfoByID(TestAppointmentID,
                    ref TestTypeID, ref LocalDrivingLicenseApplicationID, ref AppointmentDate,
                    ref PaidFees, ref CreatedByUserID, ref IsLocked, ref RetakeTestApplicationID))
                {
                    return new clsTestAppointment(TestAppointmentID, TestTypeID,
                        LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees,
                        CreatedByUserID, IsLocked, RetakeTestApplicationID);
                }

                return null;
            }

            private bool _AddNewTestAppointment()
            {
                TestAppointmentID = clsTestAppointmentsData.AddNewTestAppointment(
                    TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate,
                    PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID);

                return TestAppointmentID != -1;
            }

            private bool _UpdateTestAppointment()
            {
                return clsTestAppointmentsData.UpdateTestAppointment(
                    TestAppointmentID, AppointmentDate, IsLocked);
            }

            public bool Save()
            {
                switch (Mode)
                {
                    case enMode.AddNew:
                        if (_AddNewTestAppointment())
                        {
                            Mode = enMode.Update;
                            return true;
                        }
                        return false;

                    case enMode.Update:
                        return _UpdateTestAppointment();
                }

                return false;
            }

            public static DataTable GetApplicationTestAppointmentsPerTestType(
                int LocalDrivingLicenseApplicationID, int TestTypeID)
            {
                return clsTestAppointmentsData.GetApplicationTestAppointmentsPerTestType(
                    LocalDrivingLicenseApplicationID, TestTypeID);
            }

            public static bool HasActiveAppointment(int LocalDrivingLicenseApplicationID, int TestTypeID)
            {
                return clsTestAppointmentsData.HasActiveAppointment(
                    LocalDrivingLicenseApplicationID, TestTypeID);
            }
        }
    }

