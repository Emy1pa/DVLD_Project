using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsApplicationTypes
    {
        public int ID { set; get; }
        public string ApplicationTypeTitle { set; get; } = string.Empty;
        public decimal ApplicationFees { set; get; }

        public clsApplicationTypes() { 
            
            ID = -1;
            ApplicationTypeTitle = string.Empty;
            ApplicationFees = -1;
        }

        public clsApplicationTypes(int ApplicationTypeID, string  ApplicationTypeTitle, decimal ApplicationFees)
        {
            this.ID = ApplicationTypeID;
            this.ApplicationTypeTitle = ApplicationTypeTitle;
            this.ApplicationFees = ApplicationFees;
        }

        private bool _UpdateApplicationTypes()
        {
            return clsApplicationTypesData.UpdateApplicationTypes(this.ID, this.ApplicationTypeTitle, this.ApplicationFees);
        }

        public bool _Save()
        {
            return _UpdateApplicationTypes();
        }

        public static DataTable GetAllApplicationTypes()
        {
            return clsApplicationTypesData.GetAllApplicationTypes();
        }

        public static int GetALLApplicationTypesCount()
        {
            return clsApplicationTypesData.GetApplicationTypesCount();
        }

        public static clsApplicationTypes Find(int ID)
        {
            string ApplicationTitle = "";
            decimal Fees = 0;


            if (clsApplicationTypesData.GetApplicationTypeInfoByID(ID, ref ApplicationTitle, ref Fees))
            {
                return new clsApplicationTypes(ID, ApplicationTitle, Fees);
            }
            else
            {
                return null;
            }
        }
    }
}
