using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DVLD_BusinessLayer
{
    public class clsUser
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int UserID { set; get; }
        public int PersonID { set; get; }
        public clsPerson PersonInfo { set; get; }
        public string UserName { set; get; }
        public string Password { set; get; }
        public bool IsActive { set; get; }
        public clsUser()
        {
            this.UserID = -1;
            this.PersonID = -1;
            this.PersonInfo = new clsPerson();
            this.UserName = string.Empty;
            this.Password = string.Empty;
            this.IsActive = true;
            Mode = enMode.AddNew;
        }
        private clsUser(int UserID, int PersonID, clsPerson PersonInfo, string UserName, string Password, bool IsActive)
        {
            this.UserID = UserID;
            this.PersonID = PersonID;
            this.PersonInfo = PersonInfo;
            this.UserName = UserName;
            this.Password = Password;
            this.IsActive = IsActive;
            Mode = enMode.Update;
        }
        public static DataTable GetAllUsers()
        {
            return clsUsersData.GetAllUsersInfo();
        }
        public static int GetALLUsersCount()
        {
            return clsUsersData.GetUsersCount();
        }
        public static DataTable GetUsersByUserID(int UserID)
        {
            return clsUsersData.GetUserByID(UserID);
        }
        public static DataTable GetUserByPersonID(int ID)
        {
            return clsUsersData.GetUserByPersonID(ID);
        }
        public static DataTable GetUsersByUserName(string UserName)
        {
            return clsUsersData.GetUserByUserName(UserName);
        }
        public static DataTable GetUsersByFullName(string FullName)
        {
            return clsUsersData.GetUserByFullName(FullName);

        }
        public static DataTable GetUsersByIsActive()
        {
            return clsUsersData.GetAllActiveUsers();
        }
        public static DataTable GetUsersByIsNotActive()
        {
            return clsUsersData.GetAllInActiveUsers();
        }

       
        public static bool IsUserExistForPersonID(int PersonID)
        {
            return clsUsersData.IsUserExistForPersonID(PersonID);
        }
    }
}
