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
                throw new Exception("Error retrieving all users information: ", ex);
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
    }
}
