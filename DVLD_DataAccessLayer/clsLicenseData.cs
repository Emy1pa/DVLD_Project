using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public class clsLicenseData
    {
        // ---------------- Ajouter un permis ----------------
        public static int AddNewLicense(int ApplicationID, int DriverID, int LicenseClass,
            DateTime IssueDate, DateTime ExpirationDate, string Notes,
            decimal PaidFees, bool IsActive, byte IssueReason, int CreatedByUserID)
        {
            int LicenseID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO Licenses
                             (ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate,
                              Notes, PaidFees, IsActive, IssueReason, CreatedByUserID)
                             VALUES
                             (@ApplicationID, @DriverID, @LicenseClass, @IssueDate, @ExpirationDate,
                              @Notes, @PaidFees, @IsActive, @IssueReason, @CreatedByUserID);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@LicenseClass", LicenseClass);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@IssueReason", IssueReason);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            // Notes vide → NULL dans la base
            if (string.IsNullOrWhiteSpace(Notes))
                command.Parameters.AddWithValue("@Notes", DBNull.Value);
            else
                command.Parameters.AddWithValue("@Notes", Notes);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                    LicenseID = Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding new license.", ex);
            }
            finally
            {
                connection.Close();
            }

            return LicenseID;
        }
        public static int GetLicenseIDByApplicationID(int ApplicationID)
        {
            int LicenseID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT TOP 1 LicenseID FROM Licenses WHERE ApplicationID = @ApplicationID;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                    LicenseID = Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                throw new Exception("Error finding license by ApplicationID.", ex);
            }
            finally
            {
                connection.Close();
            }

            return LicenseID;
        }

        // ---------------- Lire un permis par son ID ----------------
        public static bool GetLicenseInfoByID(int LicenseID, ref int ApplicationID, ref int DriverID,
            ref int LicenseClass, ref DateTime IssueDate, ref DateTime ExpirationDate,
            ref string Notes, ref decimal PaidFees, ref bool IsActive,
            ref byte IssueReason, ref int CreatedByUserID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Licenses WHERE LicenseID = @LicenseID;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    ApplicationID   = (int)reader["ApplicationID"];
                    DriverID        = (int)reader["DriverID"];
                    LicenseClass    = (int)reader["LicenseClass"];
                    IssueDate       = (DateTime)reader["IssueDate"];
                    ExpirationDate  = (DateTime)reader["ExpirationDate"];
                    PaidFees        = (decimal)reader["PaidFees"];
                    IsActive        = (bool)reader["IsActive"];
                    IssueReason     = (byte)reader["IssueReason"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];

                    // Notes peut être NULL dans la base
                    Notes = reader["Notes"] == DBNull.Value ? "" : (string)reader["Notes"];
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error finding license by ID.", ex);
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        // ---------------- Le permis est-il retenu (détention non libérée) ? ----------------
        public static bool IsLicenseDetained(int LicenseID)
        {
            bool isDetained = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT TOP 1 1 FROM DetainedLicenses
                             WHERE LicenseID = @LicenseID AND IsReleased = 0;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                isDetained = (result != null);
            }
            catch (Exception ex)
            {
                throw new Exception("Error checking if license is detained.", ex);
            }
            finally
            {
                connection.Close();
            }

            return isDetained;
        }
    }
}
