using Library_Utility;
using Libray_DataAccessLayer;
using Npgsql;
using System;
using System.Data;

namespace Library_DataAccessLayer
{
    public class clsGenreData
    {
        public static bool GetGenreInfoByID(int? GenreID, ref string GenreName, ref string Description)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT * 
                            FROM Genres 
                            WHERE GenreID = @GenreID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@GenreID", (object)GenreID ?? DBNull.Value);

                        using (NpgsqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                IsFound = true;

                                GenreName = (reader["GenreName"] != DBNull.Value) ? (string)reader["GenreName"] : null;
                                Description = (reader["Description"] != DBNull.Value) ? (string)reader["Description"] : null;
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

        public static bool GetGenreInfoByName(string GenreName, ref int? GenreID, ref string Description)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT * 
                            FROM Genres 
                            WHERE GenreName = @GenreName;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@GenreName", (object)GenreName ?? DBNull.Value);

                        using (NpgsqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                IsFound = true;

                                GenreID = (reader["GenreID"] != DBNull.Value) ? (int?)reader["GenreID"] : null;
                                Description = (reader["Description"] != DBNull.Value) ? (string)reader["Description"] : null;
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

        public static bool IsGenreExist(int? GenreID)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT 1 
                             FROM Genres
                             WHERE GenreID = @GenreID
                             LIMIT 1;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@GenreID", (object)GenreID ?? DBNull.Value);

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

        public static bool IsGenreExist(string GenreName)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT 1 
                             FROM Genres
                             WHERE GenreName = @GenreName
                             LIMIT 1;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@GenreName", (object)GenreName ?? DBNull.Value);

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

        public static int? AddNewGenre(string GenreName, string Description)
        {
            int? GenreID = null;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO Genres (GenreName,Description)
                            VALUES (@GenreName,@Description)
                            RETURNING GenreID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@GenreName", (object)GenreName ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Description", (object)Description ?? DBNull.Value);

                        object InsertedRowID = command.ExecuteScalar();

                        if (InsertedRowID != null && int.TryParse(InsertedRowID.ToString(), out int InsertedID))
                            GenreID = InsertedID;
                        else
                            GenreID = null;
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
                GenreID = null;
            }
            return GenreID;
        }

        public static bool UpdateGenreInfo(int? GenreID, string GenreName, string Description)
        {
            int rowsAffected = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE Genres
                            SET 
                            GenreName = @GenreName,
                            Description = @Description
                            WHERE GenreID = @GenreID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@GenreID", (object)GenreID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@GenreName", (object)GenreName ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Description", (object)Description ?? DBNull.Value);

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

        public static bool DeleteGenre(int? GenreID)
        {
            int rowsAffected = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"DELETE FROM Genres
                              WHERE GenreID = @GenreID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@GenreID", (object)GenreID ?? DBNull.Value);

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

        public static DataTable GetAllGenres()
        {
            DataTable Datatable = new DataTable();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT GenreID AS ""Genre ID"", GenreName AS ""Genre Name"", Description AS ""Description""
                                    FROM Genres;";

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
    }
}
