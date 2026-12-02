using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public class clsPeopleDataAccess
    {

        private const string _PeopleListQuery = @"
                SELECT People.PersonID, People.NationalNo, People.FirstName, People.SecondName,
                People.ThirdName, People.LastName, People.DateOfBirth,
                Gender = CASE WHEN People.Gendor = 0 THEN 'Male'
                         WHEN People.Gendor = 1 THEN 'Female'
                         ELSE 'Unknown' END,
                People.Phone, People.Email, Countries.CountryName
                FROM People
                LEFT JOIN Countries ON People.NationalityCountryID = Countries.CountryID";
        private static string _EscapeLike(string value)
        {
            return value
                .Replace("[", "[[]")   // ⚠️ toujours en PREMIER
                .Replace("%", "[%]")
                .Replace("_", "[_]");
        }

        public static bool GetPersonInfoByID(int PersonID, ref string NationalNo, ref string FirstName, ref string SecondName,
            ref string ThirdName, ref string LastName, ref DateTime DateOfBirth,
            ref byte Gendor, ref string Address, ref string Phone, ref string Email, ref int NationalityCountryID, ref string ImagePath)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            
            string query = "SELECT * FROM People WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    NationalNo = reader["NationalNo"].ToString();
                    FirstName = reader["FirstName"].ToString();
                    SecondName = reader["SecondName"].ToString();
                    ThirdName = reader["ThirdName"].ToString();
                    LastName = reader["LastName"].ToString();
                    DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]);
                    Gendor = Convert.ToByte(reader["Gendor"]);
                    Address = reader["Address"].ToString();
                    Phone = reader["Phone"].ToString();
                    Email = reader["Email"].ToString();
                    NationalityCountryID = Convert.ToInt32(reader["NationalityCountryID"]);

                    if (reader["ImagePath"] != DBNull.Value)
                    {
                        ImagePath = reader["ImagePath"].ToString();
                    }
                    else
                    {
                        ImagePath = string.Empty; // or set to a default value
                    }

                }
                else
                {
                    // No record found for the given PersonID
                    isFound = false;
                }

                reader.Close();

            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving person information: ", ex);
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }

        public static bool GetPersonInfoByNationalNo(ref int PersonID, string NationalNo, ref string FirstName, ref string SecondName,
          ref string ThirdName, ref string LastName, ref DateTime DateOfBirth,
          ref byte Gendor, ref string Address, ref string Phone, ref string Email, ref int NationalityCountryID, ref string ImagePath)
        
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM People WHERE NationalNo = @NationalNo";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    PersonID = Convert.ToInt32(reader["PersonID"]);
                    NationalNo = reader["NationalNo"].ToString();
                    FirstName = reader["FirstName"].ToString();
                    SecondName = reader["SecondName"].ToString();
                    ThirdName = reader["ThirdName"].ToString();
                    LastName = reader["LastName"].ToString();
                    DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]);
                    Gendor = Convert.ToByte(reader["Gendor"]);
                    Address = reader["Address"].ToString();
                    Phone = reader["Phone"].ToString();
                    Email = reader["Email"].ToString();
                    NationalityCountryID = Convert.ToInt32(reader["NationalityCountryID"]);

                    if (reader["ImagePath"] != DBNull.Value)
                    {
                        ImagePath = reader["ImagePath"].ToString();
                    }
                    else
                    {
                        ImagePath = string.Empty; // or set to a default value
                    }

                }
                else
                {
                    // No record found for the given PersonID
                    isFound = false;
                }

                reader.Close();

            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving person information: ", ex);
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }


        public static DataTable GetAllPeopleByFirstName(string FirstName)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = _PeopleListQuery + " WHERE FirstName LIKE @FirstName";
            
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@FirstName", "%" + _EscapeLike(FirstName) + "%");

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
               
                    dt.Load(reader); // Load the data from the reader into the DataTable
                
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving all people by first name: ", ex);
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
        public static DataTable GetAllPeopleBySecondName(string SecondName)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = _PeopleListQuery + " WHERE SecondName LIKE @SecondName";

            //string query = "SELECT * FROM People WHERE SecondName LIKE @SecondName";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@SecondName", "%" + _EscapeLike(SecondName) + "%");

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
               
                    dt.Load(reader); // Load the data from the reader into the DataTable
                
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving all people by second name: ", ex);
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
        public static DataTable GetAllPeopleByThirdName(string ThirdName)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = _PeopleListQuery + " WHERE ThirdName LIKE @ThirdName";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ThirdName", "%" + _EscapeLike(ThirdName) + "%");

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                
                    dt.Load(reader); // Load the data from the reader into the DataTable
                
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving all people by third name: ", ex);
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
        public static DataTable GetAllPeopleByLastName(string LastName)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = _PeopleListQuery + " WHERE LastName LIKE @LastName";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LastName", "%" + _EscapeLike(LastName) + "%");

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                
                    dt.Load(reader); // Load the data from the reader into the DataTable
                
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving all people by last name: ", ex);
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
        public static DataTable GetAllPeopleByEmail(string Email)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = _PeopleListQuery + " WHERE Email LIKE @Email";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Email", "%" + _EscapeLike(Email) + "%");

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                
                    dt.Load(reader); // Load the data from the reader into the DataTable
                
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving all people by email: ", ex);
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
        public static DataTable GetAllPeopleByPhone(string Phone)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = _PeopleListQuery + " WHERE Phone LIKE @Phone ";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Phone", "%" + _EscapeLike(Phone)   + "%");

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                
                    dt.Load(reader); // Load the data from the reader into the DataTable
                
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving all people by phone: ", ex);
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
        public static DataTable GetAllPeopleByNationalCountry(string NationalCountry) {
        
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = _PeopleListQuery + " WHERE Countries.CountryName LIKE @NationalCountry";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalCountry", "%" + _EscapeLike(NationalCountry) + "%");

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
               
                dt.Load(reader); // Load the data from the reader into the DataTable
             
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving all people by national country: ", ex);
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }
        public static DataTable GetAllMalePeople()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);



            string query = _PeopleListQuery + " WHERE Gendor = 0";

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
                throw new Exception("Error retrieving all people with gender male: ", ex);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }
        public static DataTable GetAllFemalePeople()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);



            string query = _PeopleListQuery + " WHERE Gendor = 1";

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
                throw new Exception("Error retrieving all people with gender Female: ", ex);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }

        public static DataTable GetPersonByNationalNO(string NationalNo)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = _PeopleListQuery + " WHERE NationalNo = @NationalNo";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

               
                    dt.Load(reader); // Load the data from the reader into the DataTable
                
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving person with national number ", ex);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }


        public static DataTable GetPersonByID(int PersonID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = _PeopleListQuery + " WHERE PersonID = @PersonID";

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
                throw new Exception("Error retrieving person with ID " + PersonID + ": ", ex);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }


        public static bool GetPersonInfoByNationality(ref int PersonID, ref string NationalNo, ref string FirstName, ref string SecondName,
       ref string ThirdName, ref string LastName, ref DateTime DateOfBirth,
       ref byte Gendor, ref string Address, ref string Phone, ref string Email, int NationalityCountryID, ref string ImagePath
       )
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM People WHERE NationalityCountryID = @NationalityCountryID";



            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    PersonID = Convert.ToInt32(reader["PersonID"]);
                    NationalNo = reader["NationalNo"].ToString();
                    FirstName = reader["FirstName"].ToString();
                    SecondName = reader["SecondName"].ToString();
                    ThirdName = reader["ThirdName"].ToString();
                    LastName = reader["LastName"].ToString();
                    DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]);
                    Gendor = Convert.ToByte(reader["Gendor"]);
                    Address = reader["Address"].ToString();
                    Phone = reader["Phone"].ToString();
                    Email = reader["Email"].ToString();
                    //NationalityCountryID = Convert.ToInt32(reader["NationalityCountryID"]);

                    if (reader["ImagePath"] != DBNull.Value)
                    {
                        ImagePath = reader["ImagePath"].ToString();
                    }
                    else
                    {
                        ImagePath = string.Empty; // or set to a default value
                    }

                }
                else
                {
                    // No record found for the given PersonID
                    isFound = false;
                }

                reader.Close();

            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving person information: ", ex);
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }

        public static int AddNewPerson(string NationalNo, string FirstName, string SecondName,
        string ThirdName, string LastName,
        DateTime DateOfBirth, byte Gendor, string Address,
        string Phone, string Email, int NationalityCountryID, string ImagePath
        )
        {
            //this function will return the new contact id if succeeded and -1 if not.
            int PersonID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO People (NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath) 
                           VALUES (@NationalNo, @FirstName, @SecondName, @ThirdName, @LastName, @DateOfBirth, @Gendor, @Address, @Phone, @Email, @NationalityCountryID, @ImagePath); 
                           SELECT SCOPE_IDENTITY();"; // Get the last inserted ID

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);

            if (ThirdName != null && ThirdName != "")
                command.Parameters.AddWithValue("@ThirdName", ThirdName);
            else
                command.Parameters.AddWithValue("@ThirdName", DBNull.Value);

            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);

            if (Email != null && Email != "")
                command.Parameters.AddWithValue("@Email", Email);
            else
                command.Parameters.AddWithValue("@Email", DBNull.Value);

            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);

            if (ImagePath != null && ImagePath != "")
                command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                command.Parameters.AddWithValue("@ImagePath", DBNull.Value);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int isenrtedID))
                {
                    PersonID = isenrtedID;
                }

            }
            catch (Exception ex)
            {
                throw new Exception("Error adding new person: ", ex);
            }
            finally
            {
                connection.Close();
            }

            return PersonID;
        }

        public static bool UpdatePerson(int PersonID, string NationalNo, string FirstName, string SecondName,
            string ThirdName, string LastName,
            DateTime DateOfBirth, byte Gendor, string Address,
            string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            bool isUpdated = false;
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE People 
                             SET NationalNo = @NationalNo,
                                 FirstName = @FirstName, 
                                 SecondName = @SecondName, 
                                 ThirdName = @ThirdName, 
                                 LastName = @LastName, 
                                 DateOfBirth = @DateOfBirth, 
                                 Gendor = @Gendor, 
                                 Address = @Address, 
                                 Phone = @Phone, 
                                 Email = @Email, 
                                 NationalityCountryID = @NationalityCountryID,
                                 ImagePath = @ImagePath
                             WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);

            if (ThirdName != null && ThirdName != "")
                command.Parameters.AddWithValue("@ThirdName", ThirdName);
            else
                command.Parameters.AddWithValue("@ThirdName", DBNull.Value);

            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);

            if (Email != null && Email != "")
                command.Parameters.AddWithValue("@Email", Email);
            else
                command.Parameters.AddWithValue("@Email", DBNull.Value);

            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);

            if (ImagePath != null && ImagePath != "")
                command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                command.Parameters.AddWithValue("@ImagePath", DBNull.Value);
            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();
                isUpdated = rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating person: ", ex);
            }
            finally
            {
                connection.Close();
            }
            return isUpdated;







        }

        public static DataTable GetAllPeopleInfo()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            //string query = "SELECT PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath FROM People";

            string query = _PeopleListQuery;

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
                throw new Exception("Error retrieving all people information: ", ex);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }
        public static int GetPeopleCount()
        {
            int count = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT COUNT(*) FROM People";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {

                connection.Open();
                object result = command.ExecuteScalar();

                count = (result != null) ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving all people information: ", ex);
            }
            finally
            {
                connection.Close();
            }

            return count;

        }
        public static bool DeletePerson(int PersonID)
        {
            bool isDeleted = false;
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "DELETE FROM People WHERE PersonID = @PersonID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);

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
                    throw new Exception("Error deleting person: ", ex);
            }
            finally
            {
                connection.Close();
            }
            return isDeleted;

        }
        public static bool IsPersonExist(int PersonID)
        {

            bool isExist = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT Found=1 FROM People WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                isExist = reader.HasRows;

                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error checking if person exists: ", ex);
            }
            finally
            {
                connection.Close();
            }

            return isExist;
        }
        public static bool IsPersonExistByNationalNo(string NationalNo)
        {

            bool isExist = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT Found=1 FROM People WHERE NationalNo = @NationalNo";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                isExist = reader.HasRows;

                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error checking if national number exists: " ,ex);
            }
            finally
            {
                connection.Close();
            }

            return isExist;
        }

    }

}

