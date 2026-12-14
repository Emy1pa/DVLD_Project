using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsLicenseClasses
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int ID { set; get; }

        public string ClassName { get; set; } = string.Empty;

        public string ClassDescription { get; set; }

        public byte MinimumAllowedAge { get; set; }

        public byte DefaultValidityLength { get; set; }

        public float ClassFees { get; set; }


        public clsLicenseClasses()
        {
            this.ID = -1;
            this.ClassName = string.Empty;
            this.ClassDescription = string.Empty;
            this.MinimumAllowedAge = 0;
            this.DefaultValidityLength = 0;
            this.ClassFees = 0.0f;
            Mode = enMode.AddNew;
        }

        public clsLicenseClasses(int ID, string ClassName, string ClassDescription, byte MinimumAllowedAge, byte DefaultValidityLength, float ClassFees)
        {
            this.ID = ID;
            this.ClassName = ClassName;
            this.ClassDescription = ClassDescription;
            this.MinimumAllowedAge = MinimumAllowedAge;
            this.DefaultValidityLength = DefaultValidityLength;
            this.ClassFees = ClassFees;
            Mode = enMode.Update;
        }

        public static DataTable GetAllLicensesClasses()
        {
            return clsLicensesData.GetAllLicenseClasses();

        }

        public static clsLicenseClasses Find(int ID)
        {
            string ClassName = string.Empty, ClassDescription = string.Empty;
            byte MinimumAllowedAge = 0, DefaultValidityLength = 0;
            float ClassFees = 0.0f;

            if (clsLicensesData.GetLicenseInfoByID(ID, ref ClassName, ref MinimumAllowedAge, ref DefaultValidityLength, ref ClassFees))
                return new clsLicenseClasses(ID, ClassName, ClassDescription, MinimumAllowedAge, DefaultValidityLength, ClassFees);
            else
                return null;
        }

        public static clsLicenseClasses FindByClasseName(string ClassName)
        {

            int ID = -1; 
            string ClassDescription = string.Empty;
            byte MinimumAllowedAge = 0, DefaultValidityLength = 0;
            float ClassFees = 0.0f;

            if (clsLicensesData.GetLicenseInfoByClassName(ref ID, ClassName, ref MinimumAllowedAge, ref DefaultValidityLength, ref ClassFees))
                return new clsLicenseClasses(ID, ClassName, ClassDescription, MinimumAllowedAge, DefaultValidityLength, ClassFees);
            else
                return null;
        }
    }
}
