using Library_Utility;
using Libray_DataAccessLayer;
using Npgsql;
using System;
using System.Data;

namespace Library_DataAccessLayer
{
    public class clsPersonData
    {
        // char? -> text parameter (Postgres CHAR(1) column accepts it on INSERT/UPDATE)
        private static object GenderToDb(char? Gender)
        {
            return Gender.HasValue ? (object)Gender.Value.ToString() : DBNull.Value;
        }

        // CHAR(1) comes back as a string; blank/NULL -> null
        private static char? GenderFromDb(object value)
        {
            if (value == null || value == DBNull.Value)
                return null;

            string s = value.ToString().Trim();
            return s.Length > 0 ? (char?)s[0] : null;
        }

        public static bool GetPersonInfoByID(int? PersonID, ref string FirstName, ref string LastName, ref string NationalNo,
            ref char? Gender, ref DateTime? BirthDate, ref string Address, ref string Phone,
            ref string Email, ref int? NationalityCountryID, ref string PersonalImagePath, ref string Password)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT * 
                            FROM People 
                            WHERE PersonID = @PersonID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PersonID", (object)PersonID ?? DBNull.Value);

                        using (NpgsqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                IsFound = true;

                                FirstName = (reader["FirstName"] != DBNull.Value) ? (string)reader["FirstName"] : null;
                                LastName = (reader["LastName"] != DBNull.Value) ? (string)reader["LastName"] : null;
                                NationalNo = (reader["NationalNo"] != DBNull.Value) ? (string)reader["NationalNo"] : null;
                                Gender = GenderFromDb(reader["Gender"]);
                                BirthDate = (reader["BirthDate"] != DBNull.Value) ? (DateTime?)reader["BirthDate"] : null;
                                Address = (reader["Address"] != DBNull.Value) ? (string)reader["Address"] : null;
                                Phone = (reader["Phone"] != DBNull.Value) ? (string)reader["Phone"] : null;
                                Email = (reader["Email"] != DBNull.Value) ? (string)reader["Email"] : null;
                                NationalityCountryID = (reader["NationalityCountryID"] != DBNull.Value) ? (int?)reader["NationalityCountryID"] : null;
                                PersonalImagePath = (reader["PersonalImagePath"] != DBNull.Value) ? (string)reader["PersonalImagePath"] : null;
                                Password = (reader["Password"] != DBNull.Value) ? (string)reader["Password"] : null;
                            }
                            else
                            {
                                IsFound = false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
                IsFound = false;
            }
            return IsFound;
        }

        public static bool GetPersonInfoByNationalNo(string NationalNo, ref int? PersonID, ref string FirstName, ref string LastName,
            ref char? Gender, ref DateTime? BirthDate, ref string Address, ref string Phone,
            ref string Email, ref int? NationalityCountryID, ref string PersonalImagePath, ref string Password)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT * 
                            FROM People 
                            WHERE NationalNo = @NationalNo;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@NationalNo", (object)NationalNo ?? DBNull.Value);

                        using (NpgsqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                IsFound = true;

                                PersonID = (reader["PersonID"] != DBNull.Value) ? (int?)reader["PersonID"] : null;
                                FirstName = (reader["FirstName"] != DBNull.Value) ? (string)reader["FirstName"] : null;
                                LastName = (reader["LastName"] != DBNull.Value) ? (string)reader["LastName"] : null;
                                Gender = GenderFromDb(reader["Gender"]);
                                BirthDate = (reader["BirthDate"] != DBNull.Value) ? (DateTime?)reader["BirthDate"] : null;
                                Address = (reader["Address"] != DBNull.Value) ? (string)reader["Address"] : null;
                                Phone = (reader["Phone"] != DBNull.Value) ? (string)reader["Phone"] : null;
                                Email = (reader["Email"] != DBNull.Value) ? (string)reader["Email"] : null;
                                NationalityCountryID = (reader["NationalityCountryID"] != DBNull.Value) ? (int?)reader["NationalityCountryID"] : null;
                                PersonalImagePath = (reader["PersonalImagePath"] != DBNull.Value) ? (string)reader["PersonalImagePath"] : null;
                                Password = (reader["Password"] != DBNull.Value) ? (string)reader["Password"] : null;
                            }
                            else
                            {
                                IsFound = false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
                IsFound = false;
            }
            return IsFound;
        }

        public static bool GetPersonByEmailAndPassword(string Email, string Password,
            ref string NationalNo, ref int? PersonID, ref string FirstName, ref string LastName,
            ref char? Gender, ref DateTime? BirthDate, ref string Address, ref string Phone,
            ref int? NationalityCountryID, ref string PersonalImagePath)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT * 
                            FROM People 
                            WHERE Email = @Email AND Password = @Password;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Password", (object)Password ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Email", (object)Email ?? DBNull.Value);

                        using (NpgsqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                IsFound = true;

                                PersonID = (reader["PersonID"] != DBNull.Value) ? (int?)reader["PersonID"] : null;
                                FirstName = (reader["FirstName"] != DBNull.Value) ? (string)reader["FirstName"] : null;
                                LastName = (reader["LastName"] != DBNull.Value) ? (string)reader["LastName"] : null;
                                Gender = GenderFromDb(reader["Gender"]);
                                BirthDate = (reader["BirthDate"] != DBNull.Value) ? (DateTime?)reader["BirthDate"] : null;
                                Address = (reader["Address"] != DBNull.Value) ? (string)reader["Address"] : null;
                                Phone = (reader["Phone"] != DBNull.Value) ? (string)reader["Phone"] : null;
                                NationalNo = (reader["NationalNo"] != DBNull.Value) ? (string)reader["NationalNo"] : null;
                                NationalityCountryID = (reader["NationalityCountryID"] != DBNull.Value) ? (int?)reader["NationalityCountryID"] : null;
                                PersonalImagePath = (reader["PersonalImagePath"] != DBNull.Value) ? (string)reader["PersonalImagePath"] : null;
                            }
                            else
                            {
                                IsFound = false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
                IsFound = false;
            }
            return IsFound;
        }

        public static bool IsPersonExist(int? PersonID)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT 1 
                             FROM People
                             WHERE PersonID = @PersonID
                             LIMIT 1;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PersonID", (object)PersonID ?? DBNull.Value);

                        object result = command.ExecuteScalar();

                        IsFound = (result != null);
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
                IsFound = false;
            }
            return IsFound;
        }

        public static bool IsPersonExistByNationalNo(string NationalNo)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT 1 
                             FROM People
                             WHERE NationalNo = @NationalNo
                             LIMIT 1;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@NationalNo", (object)NationalNo ?? DBNull.Value);

                        object result = command.ExecuteScalar();

                        IsFound = (result != null);
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
                IsFound = false;
            }
            return IsFound;
        }

        public static bool IsPersonExistByEmail(string Email)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT 1 
                             FROM People
                             WHERE Email = @Email
                             LIMIT 1;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", (object)Email ?? DBNull.Value);

                        object result = command.ExecuteScalar();

                        IsFound = (result != null);
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
                IsFound = false;
            }
            return IsFound;
        }

        public static int? GetPersonType(int? PersonID)
        {
            int? PersonType = null;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    // The parameter is cast explicitly so PostgreSQL knows its type (CAST(.. AS integer)).
                    string query = @"SELECT 
                                    CASE 
                                        WHEN EXISTS (SELECT 1 FROM Users WHERE PersonID = CAST(@PersonID AS integer)) THEN '1'
                                        WHEN EXISTS (SELECT 1 FROM Members WHERE PersonID = CAST(@PersonID AS integer)) THEN '2'
                                        ELSE '3'
                                    END AS person_type;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PersonID", (object)PersonID ?? DBNull.Value);

                        object result = command.ExecuteScalar();

                        if (result != null && int.TryParse(result.ToString(), out int Type))
                            PersonType = Type;
                        else
                            PersonType = null;
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
                PersonType = null;
            }
            return PersonType;
        }

        public static int? AddNewPerson(string FirstName, string LastName, string NationalNo,
            char? Gender, DateTime? BirthDate, string Address, string Phone, string Email,
            int? NationalityCountryID, string PersonalImagePath, string Password)
        {
            int? PersonID = null;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO People (FirstName,LastName,NationalNo,Gender,BirthDate,Address,Phone,Email,NationalityCountryID,PersonalImagePath,Password)
                            VALUES (@FirstName,@LastName,@NationalNo,@Gender,@BirthDate,@Address,@Phone,@Email,@NationalityCountryID,@PersonalImagePath,@Password)
                            RETURNING PersonID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FirstName", (object)FirstName ?? DBNull.Value);
                        command.Parameters.AddWithValue("@LastName", (object)LastName ?? DBNull.Value);
                        command.Parameters.AddWithValue("@NationalNo", (object)NationalNo ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Gender", GenderToDb(Gender));
                        command.Parameters.AddWithValue("@BirthDate", (object)BirthDate ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Address", (object)Address ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Phone", (object)Phone ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Email", (object)Email ?? DBNull.Value);
                        command.Parameters.AddWithValue("@NationalityCountryID", (object)NationalityCountryID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@PersonalImagePath", (object)PersonalImagePath ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Password", (object)Password ?? DBNull.Value);

                        object InsertedRowID = command.ExecuteScalar();

                        if (InsertedRowID != null && int.TryParse(InsertedRowID.ToString(), out int InsertedID))
                            PersonID = InsertedID;
                        else
                            PersonID = null;
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
                PersonID = null;
            }
            return PersonID;
        }

        public static bool UpdatePersonInfo(int? PersonID, string FirstName, string LastName,
            string NationalNo, char? Gender, DateTime? BirthDate, string Address,
            string Phone, string Email, int? NationalityCountryID, string PersonalImagePath, string Password)
        {
            int rowsAffected = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE People
                            SET 
                            FirstName = @FirstName,
                            LastName = @LastName,
                            NationalNo = @NationalNo,
                            Gender = @Gender,
                            BirthDate = @BirthDate,
                            Address = @Address,
                            Phone = @Phone,
                            Email = @Email,
                            NationalityCountryID = @NationalityCountryID,
                            PersonalImagePath = @PersonalImagePath,
                            Password = @Password
                            WHERE PersonID = @PersonID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PersonID", (object)PersonID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@FirstName", (object)FirstName ?? DBNull.Value);
                        command.Parameters.AddWithValue("@LastName", (object)LastName ?? DBNull.Value);
                        command.Parameters.AddWithValue("@NationalNo", (object)NationalNo ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Gender", GenderToDb(Gender));
                        command.Parameters.AddWithValue("@BirthDate", (object)BirthDate ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Address", (object)Address ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Phone", (object)Phone ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Email", (object)Email ?? DBNull.Value);
                        command.Parameters.AddWithValue("@NationalityCountryID", (object)NationalityCountryID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@PersonalImagePath", (object)PersonalImagePath ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Password", (object)Password ?? DBNull.Value);

                        rowsAffected = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
                rowsAffected = 0;
            }
            return rowsAffected != 0;
        }

        public static bool DeletePerson(int? PersonID)
        {
            int rowsAffected = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"DELETE FROM People
                              WHERE PersonID = @PersonID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PersonID", (object)PersonID ?? DBNull.Value);

                        rowsAffected = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
            }
            return rowsAffected != 0;
        }

        public static DataTable GetAllPeople()
        {
            DataTable Datatable = new DataTable();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    // Quoted aliases keep the original upper/lower case in the column headers
                    // (PostgreSQL would otherwise return personid, firstname, ...).
                    string query = @"SELECT PersonID AS ""PersonID"", FirstName AS ""FirstName"", LastName AS ""LastName"",
                                    NationalNo AS ""NationalNo"", Gender AS ""Gender"", BirthDate AS ""BirthDate"",
                                    Address AS ""Address"", Phone AS ""Phone"", Email AS ""Email"",
                                    NationalityCountryID AS ""NationalityCountryID"",
                                    PersonalImagePath AS ""PersonalImagePath"", Password AS ""Password""
                                    FROM People;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        using (NpgsqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                Datatable.Load(reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
            }
            return Datatable;
        }

        public static bool UpdatePassword(int? PersonID, string NewPassword)
        {
            int rowsAffected = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE People
                            SET 
                            Password = @Password
                            WHERE PersonID = @PersonID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PersonID", (object)PersonID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Password", (object)NewPassword ?? DBNull.Value);

                        rowsAffected = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
                rowsAffected = 0;
            }
            return rowsAffected != 0;
        }
    }
}
