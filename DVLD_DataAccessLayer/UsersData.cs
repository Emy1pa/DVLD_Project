using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public class clsUsersData
    {
        private const string _UsersListQuery = @"SELECT UserID, Users.PersonID, FullName = People.FirstName + ' ' + People.SecondName
                           + ' ' + ISNULL(People.ThirdName + ' ', '') + People.LastName, UserName, IsActive FROM Users
                           INNER JOIN People ON People.PersonID = Users.PersonID";
        private static string _EscapeLike(string value)
        {
            return value
                .Replace("[", "[[]")   // ⚠️ toujours en PREMIER
                .Replace("%", "[%]")
                .Replace("_", "[_]");
        }
        public static DataTable GetAllUsersInfo()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = _UsersListQuery;

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();


                dt.Load(reader); // Load the data from the reader into the DataTable

                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving all users information: ", ex);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }
        public static int GetUsersCount()
        {
            int count = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT COUNT(*) FROM Users";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {

                connection.Open();
                object result = command.ExecuteScalar();

                count = (result != null) ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error counting users: ", ex);
            }
            finally
            {
                connection.Close();
            }

            return count;

        }
        public static DataTable GetUserByID(int UserID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = _UsersListQuery + " WHERE UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();


                dt.Load(reader); // Load the data from the reader into the DataTable

                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving user with ID " + UserID + ": ", ex);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }
        public static DataTable GetUserByPersonID(int PersonID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = _UsersListQuery + " WHERE Users.PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();


                dt.Load(reader); // Load the data from the reader into the DataTable

                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving user with PersonID " + PersonID + ": ", ex);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }
        public static DataTable GetUserByUserName(string UserName)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = _UsersListQuery + " WHERE UserName LIKE @UserName";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserName", "%" + _EscapeLike(UserName) + "%");

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();


                dt.Load(reader); // Load the data from the reader into the DataTable

                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving user with UserName " + UserName + ": ", ex);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }
        public static DataTable GetUserByFullName(string FullName)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = _UsersListQuery + @" WHERE People.FirstName + ' ' + People.SecondName
                           + ' ' + ISNULL(People.ThirdName + ' ', '') + People.LastName LIKE @FullName";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@FullName", "%" + _EscapeLike(FullName) + "%");


            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();


                dt.Load(reader); // Load the data from the reader into the DataTable

                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving user with FullName " + FullName + ": ", ex);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }
        public static DataTable GetAllActiveUsers()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);



            string query = _UsersListQuery + " WHERE IsActive = 1";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();


                dt.Load(reader); // Load the data from the reader into the DataTable

                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving all active users: ", ex);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }
        public static DataTable GetAllInActiveUsers()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);



            string query = _UsersListQuery + " WHERE IsActive = 0";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();


                dt.Load(reader); // Load the data from the reader into the DataTable

                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving all inactive users: ", ex);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }

        public static bool IsUserExistForPersonID(int PersonID)
        {
            bool exists = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT COUNT(*) FROM Users WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                int count = (result != null) ? Convert.ToInt32(result) : 0;
                exists = count > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error checking if user exists for PersonID " + PersonID + ": ", ex);
            }
            finally
            {
                connection.Close();
            }
            return exists;
        }

        public static int AddNewUser(int PersonID, string UserName, string Password
            , bool IsActive )
        {
            //this function will return the new UserID id if succeeded and -1 if not.
             int UserID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO Users (PersonID, UserName, Password, IsActive) 
                           VALUES (@PersonID, @UserName, @Password, @IsActive); 
                           SELECT SCOPE_IDENTITY();"; // Get the last inserted ID

            
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    UserID = insertedID;
                }

            }
            catch (Exception ex)
            {
                throw new Exception("Error adding new user: ", ex);
            }
            finally
            {
                connection.Close();
            }

            return UserID;
        }

        public static bool UpdateUser(int UserID, string UserName, string Password, bool IsActive)
        {
            bool isUpdated = false;
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Users 
                             SET     UserName = @UserName, 
                                     Password = @Password, 
                                     IsActive = @IsActive
                             WHERE UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            
            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();
                isUpdated = rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating user: " + UserID + ": ", ex);
            }
            finally
            {
                connection.Close();
            }
            return isUpdated;







        }

        public static bool DeleteUser(int UserID)
        {
            bool isDeleted = false;
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "DELETE FROM Users WHERE UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
                isDeleted = rowsAffected > 0;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    isDeleted = false;
                else
                    throw new Exception("Error deleting user: ", ex);
            }
            finally
            {
                connection.Close();
            }
            return isDeleted;
        }
        public static bool IsUserNameExist(string UserName)
        {
            bool exists = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT Found = 1 FROM Users WHERE UserName = @UserName";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);

            try
            {
                connection.Open();
                exists = command.ExecuteScalar() != null;
            }
            catch (Exception ex)
            {
                throw new Exception("Error checking UserName " + UserName + ": ", ex);
            }
            finally
            {
                connection.Close();
            }
            return exists;
        }

        public static bool GetUserInfoByID(int UserID, ref int PersonID, ref string UserName, ref string Password, ref bool IsActive)
        {
            bool found = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT * FROM Users WHERE UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    PersonID = reader.GetInt32(0);
                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];
                    found = true;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving user info for UserID " + UserID + ": ", ex);
            }
            finally
            {
                connection.Close();
            }
            return found;
        }
        public static bool GetUserInfoByUserName(string UserName, ref int UserID, ref int PersonID, ref string Password, ref bool IsActive)
        {
            bool found = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT * FROM Users WHERE UserName = @UserName";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    UserID = (int)reader["UserID"];
                    PersonID = (int)reader["PersonID"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];
                    found = true;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving user info for UserName " + UserName + ": ", ex);
            }
            finally
            {
                connection.Close();
            }
            return found;
        }
    }
}
