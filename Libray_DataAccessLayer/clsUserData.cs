using Library_Utility;
using Libray_DataAccessLayer;
using Npgsql;
using System;
using System.Data;

namespace Library_DataAccessLayer
{
    public class clsUserData
    {
        public static bool GetUserInfoByID(int? UserID, ref int? PersonID, ref string UserName, ref short? Permissions, ref bool? IsActive)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT * 
                            FROM Users 
                            WHERE UserID = @UserID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", (object)UserID ?? DBNull.Value);

                        using (NpgsqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                IsFound = true;

                                PersonID = (reader["PersonID"] != DBNull.Value) ? (int?)reader["PersonID"] : null;
                                UserName = (reader["UserName"] != DBNull.Value) ? (string)reader["UserName"] : null;
                                Permissions = (reader["Permissions"] != DBNull.Value) ? (short?)reader["Permissions"] : null;
                                IsActive = (reader["IsActive"] != DBNull.Value) ? (bool?)reader["IsActive"] : null;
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

        public static bool GetUserInfoByName(string UserName, ref int? UserID, ref int? PersonID, ref short? Permissions, ref bool? IsActive)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT * 
                            FROM Users 
                            WHERE UserName = @UserName;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserName", (object)UserName ?? DBNull.Value);

                        using (NpgsqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                IsFound = true;

                                PersonID = (reader["PersonID"] != DBNull.Value) ? (int?)reader["PersonID"] : null;
                                UserID = (reader["UserID"] != DBNull.Value) ? (int?)reader["UserID"] : null;
                                Permissions = (reader["Permissions"] != DBNull.Value) ? (short?)reader["Permissions"] : null;
                                IsActive = (reader["IsActive"] != DBNull.Value) ? (bool?)reader["IsActive"] : null;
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

        public static bool GetUserInfoByPersonID(int? PersonID, ref string UserName, ref int? UserID, ref short? Permissions, ref bool? IsActive)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT * 
                            FROM Users 
                            WHERE PersonID = @PersonID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PersonID", (object)PersonID ?? DBNull.Value);

                        using (NpgsqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                IsFound = true;

                                UserName = (reader["UserName"] != DBNull.Value) ? (string)reader["UserName"] : null;
                                UserID = (reader["UserID"] != DBNull.Value) ? (int?)reader["UserID"] : null;
                                Permissions = (reader["Permissions"] != DBNull.Value) ? (short?)reader["Permissions"] : null;
                                IsActive = (reader["IsActive"] != DBNull.Value) ? (bool?)reader["IsActive"] : null;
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

        public static bool IsUserExist(int? UserID)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT 1 
                             FROM Users
                             WHERE UserID = @UserID
                             LIMIT 1;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", (object)UserID ?? DBNull.Value);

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

        public static bool IsUserExistByPersonID(int? PersonID)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT 1 
                             FROM Users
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

        public static bool IsUserExist(string UserName)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT 1 
                             FROM Users
                             WHERE UserName = @UserName
                             LIMIT 1;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserName", (object)UserName ?? DBNull.Value);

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

        public static int? AddNewUser(int? PersonID, string UserName, short? Permissions, bool? IsActive)
        {
            int? UserID = null;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    // SCOPE_IDENTITY() does not exist in PostgreSQL: RETURNING gives the new id.
                    string query = @"INSERT INTO Users (PersonID,UserName,Permissions,IsActive)
                            VALUES (@PersonID,@UserName,@Permissions,@IsActive)
                            RETURNING UserID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PersonID", (object)PersonID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@UserName", (object)UserName ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Permissions", (object)Permissions ?? DBNull.Value);
                        command.Parameters.AddWithValue("@IsActive", (object)IsActive ?? DBNull.Value);

                        object InsertedRowID = command.ExecuteScalar();

                        if (InsertedRowID != null && int.TryParse(InsertedRowID.ToString(), out int InsertedID))
                            UserID = InsertedID;
                        else
                            UserID = null;
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
                UserID = null;
            }
            return UserID;
        }

        public static bool UpdateUserInfo(int? UserID, int? PersonID, string UserName, short? Permissions, bool? IsActive)
        {
            int rowsAffected = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE Users
                            SET 
                            PersonID = @PersonID,
                            UserName = @UserName,
                            Permissions = @Permissions,
                            IsActive = @IsActive
                            WHERE UserID = @UserID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", (object)UserID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@PersonID", (object)PersonID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@UserName", (object)UserName ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Permissions", (object)Permissions ?? DBNull.Value);
                        command.Parameters.AddWithValue("@IsActive", (object)IsActive ?? DBNull.Value);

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

        public static bool DeleteUser(int? UserID)
        {
            int rowsAffected = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    // PostgreSQL needs the FROM keyword in DELETE.
                    string query = @"DELETE FROM Users
                              WHERE UserID = @UserID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", (object)UserID ?? DBNull.Value);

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

        public static DataTable GetAllUsers()
        {
            DataTable Datatable = new DataTable();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    // Aliases use double quotes in PostgreSQL (single quotes are for text),
                    // string concatenation uses || instead of +.
                    string query = @"SELECT Users.UserID AS ""User ID"",
                                    Users.PersonID AS ""Person ID"",
                                    People.FirstName || ' ' || People.LastName AS ""Full Name"",
                                    Users.UserName AS ""User Name"",
                                    Users.Permissions AS ""Permissions"",
                                    Users.IsActive AS ""Is Active""
                                    FROM Users
                                    INNER JOIN People ON Users.PersonID = People.PersonID;";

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

        public static int GetUsersCount()
        {
            int count = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT COUNT(*) FROM Users;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        object result = command.ExecuteScalar();

                        if (result != null && int.TryParse(result.ToString(), out int Count))
                        {
                            count = Count;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
            }
            return count;
        }
    }
}
