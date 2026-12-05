using Library_Utility;
using Libray_DataAccessLayer;
using Npgsql;
using System;
using System.Data;

namespace Library_DataAccessLayer
{
    public class clsBookCopyData
    {
        public static bool GetBookCopyInfoByID(int? BookCopyID, ref int? BookID, ref bool? AvailabilityStatus)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT * 
                            FROM BookCopies 
                            WHERE BookCopyID = @BookCopyID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BookCopyID", (object)BookCopyID ?? DBNull.Value);

                        using (NpgsqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                IsFound = true;

                                BookID = (reader["BookID"] != DBNull.Value) ? (int?)reader["BookID"] : null;
                                AvailabilityStatus = (reader["AvailabilityStatus"] != DBNull.Value) ? (bool?)reader["AvailabilityStatus"] : null;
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

        public static bool IsBookCopyExist(int? BookCopyID)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT 1 
                             FROM BookCopies
                             WHERE BookCopyID = @BookCopyID
                             LIMIT 1;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BookCopyID", (object)BookCopyID ?? DBNull.Value);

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

        public static int? AddNewBookCopy(int? BookID, bool? AvailabilityStatus)
        {
            int? BookCopyID = null;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO BookCopies (BookID,AvailabilityStatus)
                            VALUES (@BookID,@AvailabilityStatus)
                            RETURNING BookCopyID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BookID", (object)BookID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@AvailabilityStatus", (object)AvailabilityStatus ?? DBNull.Value);

                        object InsertedRowID = command.ExecuteScalar();

                        if (InsertedRowID != null && int.TryParse(InsertedRowID.ToString(), out int InsertedID))
                            BookCopyID = InsertedID;
                        else
                            BookCopyID = null;
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
                BookCopyID = null;
            }
            return BookCopyID;
        }

        public static bool UpdateBookCopyInfo(int? BookCopyID, int? BookID, bool? AvailabilityStatus)
        {
            int rowsAffected = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE BookCopies
                            SET 
                            BookID = @BookID,
                            AvailabilityStatus = @AvailabilityStatus
                            WHERE BookCopyID = @BookCopyID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BookCopyID", (object)BookCopyID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@BookID", (object)BookID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@AvailabilityStatus", (object)AvailabilityStatus ?? DBNull.Value);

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

        public static bool UpdateBookCopyAvailabilityStatus(int? BookCopyID, bool? AvailabilityStatus)
        {
            int rowsAffected = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE BookCopies
                            SET 
                            AvailabilityStatus = @AvailabilityStatus
                            WHERE BookCopyID = @BookCopyID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BookCopyID", (object)BookCopyID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@AvailabilityStatus", (object)AvailabilityStatus ?? DBNull.Value);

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

        public static bool DeleteBookCopy(int? BookCopyID)
        {
            int rowsAffected = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"DELETE FROM BookCopies
                              WHERE BookCopyID = @BookCopyID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BookCopyID", (object)BookCopyID ?? DBNull.Value);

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

        public static bool DeleteBookCopies(int? BookID)
        {
            int totalBookCopies = GetNumberOfTableCopies(BookID);

            int rowsAffected = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"DELETE FROM BookCopies
                              WHERE BookID = @BookID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BookID", (object)BookID ?? DBNull.Value);

                        rowsAffected = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
            }
            return rowsAffected == totalBookCopies;
        }

        public static DataTable GetAllBookCopies()
        {
            DataTable Datatable = new DataTable();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    // Quoted aliases keep the original upper/lower case of the column names.
                    string query = @"SELECT BookCopyID AS ""BookCopyID"", BookID AS ""BookID"",
                                    AvailabilityStatus AS ""AvailabilityStatus""
                                    FROM BookCopies;";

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

        public static DataTable GetAllBookCopies(int? BookID)
        {
            DataTable Datatable = new DataTable();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT BookCopyID AS ""BookCopyID"", BookID AS ""BookID"",
                                    AvailabilityStatus AS ""AvailabilityStatus""
                                    FROM BookCopies WHERE BookID = @BookID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BookID", (object)BookID ?? DBNull.Value);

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

        public static int GetNumberOfTableCopies(int? BookID)
        {
            int CopiesCount = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT COUNT(BookCopyID)
                                     FROM BookCopies WHERE BookID = @BookID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BookID", (object)BookID ?? DBNull.Value);

                        object rows = command.ExecuteScalar();

                        if (rows != null && int.TryParse(rows.ToString(), out int count))
                            CopiesCount = count;
                        else
                            CopiesCount = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
                CopiesCount = 0;
            }
            return CopiesCount;
        }

        public static int? GetAvailableBookCopy(int? BookID)
        {
            int? BookCopyID = null;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    // TOP 1 becomes LIMIT 1, and the boolean column is compared with TRUE.
                    string query = @"SELECT BookCopyID
                                    FROM BookCopies
                                    WHERE BookID = @BookID AND AvailabilityStatus = TRUE
                                    LIMIT 1;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BookID", (object)BookID ?? DBNull.Value);

                        object copyID = command.ExecuteScalar();

                        if (copyID != null && int.TryParse(copyID.ToString(), out int _copyID))
                            BookCopyID = _copyID;
                        else
                            BookCopyID = null;
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
                BookCopyID = null;
            }
            return BookCopyID;
        }

        public static int? GetBorrowedBookCopy(int? BookID)
        {
            int? BookCopyID = null;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();

                    string query = @"SELECT BookCopyID
                                    FROM BookCopies
                                    WHERE BookID = @BookID AND AvailabilityStatus = FALSE
                                    LIMIT 1;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BookID", (object)BookID ?? DBNull.Value);

                        object copyID = command.ExecuteScalar();

                        if (copyID != null && int.TryParse(copyID.ToString(), out int _copyID))
                            BookCopyID = _copyID;
                        else
                            BookCopyID = null;
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
                BookCopyID = null;
            }
            return BookCopyID;
        }
    }
}
