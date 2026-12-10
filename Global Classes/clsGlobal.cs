using DVLD_BusinessLayer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_PresentationLayer.Global_Classes
{
    internal class clsGlobal
    {
        public static clsUser CurrentUser;

        private static readonly string _FilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data.txt");

        private const string _Separator = "#//#";

        public static bool RememberUserNameAndPassword(string Username, string Password) {
            
            try
            {
                if(string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
                {
                    File.WriteAllText(_FilePath, string.Empty);
                    return true;
                }
                File.WriteAllText(_FilePath, $"{Username}{_Separator}{Password}");
                return true;    
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static bool GetStoredCredentials(ref string Username, ref string Password)
        {
            
            try
            {
                if (!File.Exists(_FilePath))
                    return false;

                string Line = File.ReadAllText(_FilePath).Trim();

                if (string.IsNullOrWhiteSpace(Line))
                    return false;

                string[] Result = Line.Split(new string[] { _Separator }, StringSplitOptions.None);

                if (Result.Length != 2)
                    return false;

                Username = Result[0];
                Password = Result[1];
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
