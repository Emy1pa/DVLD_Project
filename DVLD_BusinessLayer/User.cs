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
        private bool _AddNewUser()
        {
            this.UserID = clsUsersData.AddNewUser(this.PersonID, this.UserName, this.Password, this.IsActive);
            return (this.UserID != -1);
        }

        private bool _UpdateUser()
        {
            return clsUsersData.UpdateUser(this.UserID, this.UserName, this.Password, this.IsActive);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateUser();


            }
            return false;

        }
        public void SetPassword(string Password) {
            
            this.Password = BCrypt.Net.BCrypt.HashPassword(Password);
        }

        public bool VerifyPassword(string plainPassword)
        {
            try
            {
                return BCrypt.Net.BCrypt.Verify(plainPassword, this.Password);
            }
            catch (BCrypt.Net.SaltParseException)
            {
                // Le mot de passe dans la base n'est pas un hash BCrypt (ancien mot de passe en clair)
                return false;
            }
        }
        public static clsUser Find(int ID)
        {
            string UserName = "", Password = "";
            int PersonID = -1;
            bool IsActive = true;


            if (clsUsersData.GetUserInfoByID(ID, ref PersonID, ref UserName, ref Password, ref IsActive))
            {
                return new clsUser(ID, PersonID, clsPerson.Find(PersonID), UserName, Password, IsActive);
            }
            else
            {
                return null;
            }
        }

        public static bool DeleteUser(int UserID)
        {
            return clsUsersData.DeleteUser(UserID);
        }

        public static bool FindUserByUserName(string UserName)
        {
            return clsUsersData.IsUserNameExist(UserName);
        }

        public static clsUser FindByUserName(string username)
        {
            int UserID = -1, PersonID = -1;
            string Password = "";
            bool IsActive = false;

            if (clsUsersData.GetUserInfoByUserName(username, ref UserID, ref PersonID, ref Password, ref IsActive))
                return new clsUser(UserID, PersonID, clsPerson.Find(PersonID), username, Password, IsActive);

            else
                return null;
 
        }
        public static clsUser AuthenticateUser(string username, string password)
        {
            
            clsUser User = FindByUserName(username);

            if (User != null && User.VerifyPassword(password))
            {
                return User;
            }
            else
            {
                return null;
            }
        }
    }
}
