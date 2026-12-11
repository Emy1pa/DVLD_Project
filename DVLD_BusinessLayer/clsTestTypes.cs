using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsTestTypes
    {
        public int ID { set; get; }
        public string TestTypeTitle { set; get; } = string.Empty;
        public string TestTypeDescription { set; get; } = string.Empty;
        public decimal TestTypeFees { set; get; }

        public clsTestTypes()
        {

            ID = -1;
            TestTypeTitle = string.Empty;
            TestTypeDescription = string.Empty;
            TestTypeFees = -1;
        }

        public clsTestTypes(int TestTypeID, string TestTypeTitle, string TestTypeDescription, decimal TestTypeFees)
        {
            this.ID = TestTypeID;
            this.TestTypeTitle = TestTypeTitle;
            this.TestTypeDescription = TestTypeDescription;
            this.TestTypeFees = TestTypeFees;
        }

        private bool _UpdateTestTypes()
        {
            return clsTestTypesData.UpdateTestTypes(this.ID, this.TestTypeTitle, this.TestTypeDescription, this.TestTypeFees);
        }

        public bool _Save()
        {
            return _UpdateTestTypes();
        }

        public static DataTable GetAllTestTypes()
        {
            return clsTestTypesData.GetAllTestTypes();
        }

        public static int GetAllTestTypesCount()
        {
            return clsTestTypesData.GetTestTypesCount();
        }

        public static clsTestTypes Find(int ID)
        {
            string TestTypeTitle = "";
            string TestTypeDescription = "";
            decimal TestTypeFees = 0;

            if (clsTestTypesData.GetTestTypeInfoByID(ID, ref TestTypeTitle, ref TestTypeDescription, ref TestTypeFees))
            {
                return new clsTestTypes(ID, TestTypeTitle, TestTypeDescription, TestTypeFees);
            }
            else
            {
                return null;
            }
        }
    }
}

