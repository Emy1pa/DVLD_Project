using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public class clsLocalDrivingLicenseApplicationsData
    {
        private const string _LocalDrivingListQuery = @"SELECT
            LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID,

            LocalDrivingLicenseApplications.ApplicationID,

            LicenseClasses.ClassName AS [Driving Class],

            People.NationalNo,

            FullName =
                People.FirstName + ' ' +
                People.SecondName + ' ' +
                ISNULL(People.ThirdName + ' ', '') +
                People.LastName,

            Applications.ApplicationDate,

            [Passed Tests] =
                COUNT(CASE WHEN Tests.TestResult = 1 THEN 1 END),

            Status =
                CASE
                    WHEN Applications.ApplicationStatus = 1 THEN 'New'
                    WHEN Applications.ApplicationStatus = 2 THEN 'Cancelled'
                    WHEN Applications.ApplicationStatus = 3 THEN 'Completed'
                END

        FROM LocalDrivingLicenseApplications

        INNER JOIN LicenseClasses
            ON LocalDrivingLicenseApplications.LicenseClassID =
               LicenseClasses.LicenseClassID

        INNER JOIN Applications
            ON LocalDrivingLicenseApplications.ApplicationID =
               Applications.ApplicationID

        INNER JOIN People
            ON Applications.ApplicantPersonID = People.PersonID

        LEFT JOIN TestAppointments
            ON TestAppointments.LocalDrivingLicenseApplicationID =
               LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID

        LEFT JOIN Tests
            ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID

         ";

        private const string _GroupByQuery = @" 
        GROUP BY
            LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID,
            LocalDrivingLicenseApplications.ApplicationID,
            LicenseClasses.ClassName,
            People.NationalNo,
            People.FirstName,
            People.SecondName,
            People.ThirdName,
            People.LastName,
            Applications.ApplicationDate,
            Applications.ApplicationStatus";
        private static string _EscapeLike(string value)
        {
            return value
                .Replace("[", "[[]")   // ⚠️ toujours en PREMIER
                .Replace("%", "[%]")
                .Replace("_", "[_]");
        }
        public static int AddNewLocalDrivingLicenseApplication(
            int ApplicationID, int LicenseClassID)
        {
            int LocalDrivingLicenseApplicationID = -1;

            SqlConnection connection = new SqlConnection(
                clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO LocalDrivingLicenseApplications
                             (ApplicationID, LicenseClassID)
                             VALUES (@ApplicationID, @LicenseClassID);

                             SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    LocalDrivingLicenseApplicationID = Convert.ToInt32(result);
                }
            }
            catch
            {
                LocalDrivingLicenseApplicationID = -1;
            }
            finally
            {
                connection.Close();
            }

            return LocalDrivingLicenseApplicationID;
        }


        public static int GetPassedTestCount(int LocalDrivingApplicationID) {
            
            int count = 0;

            SqlConnection connection = new SqlConnection(
                           clsDataAccessSettings.ConnectionString);

               string Query = @"SELECT
                COUNT(CASE WHEN Tests.TestResult = 1 THEN 1 END)
                FROM LocalDrivingLicenseApplications

                LEFT JOIN TestAppointments
                    ON TestAppointments.LocalDrivingLicenseApplicationID =
                       LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID

                LEFT JOIN Tests
                    ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID

                WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID =
                      @LocalDrivingLicenseApplicationID;";

                SqlCommand cmd = new SqlCommand(Query, connection);
                cmd.Parameters.AddWithValue(
                    "@LocalDrivingLicenseApplicationID",
                    LocalDrivingApplicationID
            );
            try
            {

                connection.Open();
                object result = cmd.ExecuteScalar();

                count = (result != null) ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving passed test count: ", ex);
            }
            finally
            {
                connection.Close();
            }

            return count;
        }

        public static bool GetLocalDrivingLicenseApplicationInfoByApplicationID(
            int ApplicationID,
            ref int LocalDrivingLicenseApplicationID,
            ref int LicenseClassID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(
                clsDataAccessSettings.ConnectionString);

            string query = @"SELECT *
                             FROM LocalDrivingLicenseApplications
                             WHERE ApplicationID = @ApplicationID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    LocalDrivingLicenseApplicationID =
                        (int)reader["LocalDrivingLicenseApplicationID"];

                    LicenseClassID = (int)reader["LicenseClassID"];
                }

                reader.Close();
            }
            catch
            {
                IsFound = false;
            }
            finally
            {
                connection.Close();
            }

            return IsFound;
        }


        public static bool GetLocalDrivingApplicationByID(
            int LocalDrivingLicenseApplicationID,
            ref int ApplicationID,
            ref int LicenseClassID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(
                clsDataAccessSettings.ConnectionString);

            string query = @"SELECT *
                             FROM LocalDrivingLicenseApplications
                             WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    ApplicationID =
                        (int)reader["ApplicationID"];

                    LicenseClassID = (int)reader["LicenseClassID"];
                }

                reader.Close();
            }
            catch
            {
                IsFound = false;
            }
            finally
            {
                connection.Close();
            }

            return IsFound;
        }

        public static DataTable GetAllLocalDrivingLicenseApplicationInfo()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = _LocalDrivingListQuery + _GroupByQuery;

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
                throw new Exception("Error retrieving all local driving license applications information: ", ex);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }

        public static int GetLocalDrivingLicenseApplicationsCount()
        {
            int count = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT COUNT(*) FROM LocalDrivingLicenseApplications";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {

                connection.Open();
                object result = command.ExecuteScalar();

                count = (result != null) ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving all local driving license applications information: ", ex);
            }
            finally
            {
                connection.Close();
            }

            return count;

        }

        public static DataTable GetLocalDrivingApplicationByFullName(string FullName)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = _LocalDrivingListQuery + @" WHERE People.FirstName + ' ' + People.SecondName
                           + ' ' + ISNULL(People.ThirdName + ' ', '') + People.LastName LIKE @FullName "
                           + _GroupByQuery;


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
                throw new Exception("Error retrieving local driving application with FullName " + FullName + ": ", ex);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }

        public static DataTable GetLocalDrivingApplicationByID(int LocalDrivingApplicationID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = _LocalDrivingListQuery + " WHERE  LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingApplicationID "
                + _GroupByQuery;

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingApplicationID", LocalDrivingApplicationID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();


                dt.Load(reader); // Load the data from the reader into the DataTable

                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving local driving license application with ID " + LocalDrivingApplicationID + ": ", ex);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }

        public static DataTable GetLocalDrivingApplicationByNaionalNumber(string NationalNo)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = _LocalDrivingListQuery + " WHERE  People.NationalNo = @NationalNo "
                + _GroupByQuery;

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
                throw new Exception("Error retrieving local driving license application with NationalNo " + NationalNo + ": ", ex);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }

        public static DataTable GetNewLocalDrivingLicenseApplications()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);



            string query = _LocalDrivingListQuery + " WHERE Applications.ApplicationStatus = 1" + _GroupByQuery;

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
                throw new Exception("Error retrieving all new local driving license applications : ", ex);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }

        public static DataTable GetCompletedLocalDrivingLicenseApplications()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);



            string query = _LocalDrivingListQuery + " WHERE Applications.ApplicationStatus = 2" 
                + _GroupByQuery;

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
                throw new Exception("Error retrieving all completed local driving license applications : ", ex);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }


        public static DataTable GetCanceldLocalDrivingLicenseApplications()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);



            string query = _LocalDrivingListQuery + " WHERE Applications.ApplicationStatus = 3"
                + _GroupByQuery;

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
                throw new Exception("Error retrieving all canceld local driving license applications : ", ex);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }

        public static bool CancelLocalDrivingLicenseApplication(int ApplicationID)
        {
            bool isUpdated = false;
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Applications 
                           SET   ApplicationStatus = 2,
                           LastStatusDate = @LastStatusDate
	        WHERE ApplicationID = @ApplicationID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LastStatusDate", DateTime.Now);
            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();
                isUpdated = rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating local driving license application : " + ApplicationID + ": ", ex);
            }
            finally
            {
                connection.Close();
            }
            return isUpdated;

        }

        public static bool CompleteLocalDrivingLicenseApplication(int ApplicationID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Applications
                     SET ApplicationStatus = 3,
                         LastStatusDate = @LastStatusDate
                     WHERE ApplicationID = @ApplicationID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LastStatusDate", DateTime.Now);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error completing application : " + ApplicationID, ex);
            }
            finally
            {
                connection.Close();
            }

            return rowsAffected > 0;
        }

        public static int GetTrialsCount(int LocalDrivingApplicationID, int TestTypeID) {

            int count = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT COUNT(*)
                     FROM TestAppointments
                     INNER JOIN Tests
                         ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
                     WHERE TestAppointments.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                       AND TestAppointments.TestTypeID = @TestTypeID;";

            SqlCommand cmd = new SqlCommand(Query, connection);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingApplicationID);
            cmd.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();
                count = (result != null) ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving trials count: ", ex);
            }
            finally
            {
                connection.Close();
            }

            return count;
        }
    }
}

