using Library_Utility;
using Libray_DataAccessLayer;
using Npgsql;
using System;
using System.Data;

namespace Library_DataAccessLayer
{
    public class clsBorrowingRecordData
    {
        // Shared SELECT used by the three list queries.
        // Aliases are double-quoted (PostgreSQL), || joins strings, and the boolean
        // AvailabilityStatus column is compared with TRUE instead of 1.
        private const string _BorrowingsSelect = @"SELECT BorrowingRecords.BorrowingRecordID AS ""Borrowing ID"",
                                    People.FirstName || ' ' || People.LastName AS ""Full Name"",
                                    Members.LibraryCardNumber AS ""LibraryCard No"", Books.Title AS ""Book Title"",
                                    BookCopies.BookCopyID AS ""Borrowed Copy ID"",
                                    BorrowingRecords.BorrowingDate AS ""Borrowing Date"",
                                    BorrowingRecords.DueDate AS ""Due Date"",
                                    BorrowingRecords.ActualReturnDate AS ""Actual Return Date"",
                                    CASE 
                                        WHEN BookCopies.AvailabilityStatus = TRUE THEN 'Returned'
                                        ELSE 'Borrowed'
                                    END AS ""Book Copy Status""
                                    FROM BorrowingRecords
                                    INNER JOIN BookCopies ON BookCopies.BookCopyID = BorrowingRecords.BookCopyID
                                    INNER JOIN Members ON Members.MemberID = BorrowingRecords.MemberID
                                    INNER JOIN People ON People.PersonID = Members.PersonID 
                                    INNER JOIN Books ON Books.BookID = BookCopies.BookID";

        public static bool GetBorrowingRecordInfoByID(int? BorrowingRecordID, ref int? MemberID, ref int? BookCopyID,
            ref DateTime? BorrowingDate, ref DateTime? DueDate, ref DateTime? ActualReturnDate)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT * 
                            FROM BorrowingRecords 
                            WHERE BorrowingRecordID = @BorrowingRecordID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BorrowingRecordID", (object)BorrowingRecordID ?? DBNull.Value);

                        using (NpgsqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                IsFound = true;

                                MemberID = (reader["MemberID"] != DBNull.Value) ? (int?)reader["MemberID"] : null;
                                BookCopyID = (reader["BookCopyID"] != DBNull.Value) ? (int?)reader["BookCopyID"] : null;
                                BorrowingDate = (reader["BorrowingDate"] != DBNull.Value) ? (DateTime?)reader["BorrowingDate"] : null;
                                DueDate = (reader["DueDate"] != DBNull.Value) ? (DateTime?)reader["DueDate"] : null;
                                ActualReturnDate = (reader["ActualReturnDate"] != DBNull.Value) ? (DateTime?)reader["ActualReturnDate"] : null;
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

        public static bool GetBorrowingRecordInfoByBookCopyID(int? BookCopyID, ref int? BorrowingRecordID, ref int? MemberID,
            ref DateTime? BorrowingDate, ref DateTime? DueDate, ref DateTime? ActualReturnDate)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    // SELECT TOP 1 ... ORDER BY becomes ORDER BY ... LIMIT 1
                    string query = @"SELECT * FROM BorrowingRecords
                                    WHERE BookCopyID = @BookCopyID AND ActualReturnDate IS NULL
                                    ORDER BY BorrowingRecordID DESC
                                    LIMIT 1;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BookCopyID", (object)BookCopyID ?? DBNull.Value);

                        using (NpgsqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                IsFound = true;

                                MemberID = (reader["MemberID"] != DBNull.Value) ? (int?)reader["MemberID"] : null;
                                BorrowingRecordID = (reader["BorrowingRecordID"] != DBNull.Value) ? (int?)reader["BorrowingRecordID"] : null;
                                BorrowingDate = (reader["BorrowingDate"] != DBNull.Value) ? (DateTime?)reader["BorrowingDate"] : null;
                                DueDate = (reader["DueDate"] != DBNull.Value) ? (DateTime?)reader["DueDate"] : null;
                                ActualReturnDate = (reader["ActualReturnDate"] != DBNull.Value) ? (DateTime?)reader["ActualReturnDate"] : null;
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

        public static bool IsBorrowingRecordExist(int? BorrowingRecordID)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT 1 
                             FROM BorrowingRecords
                             WHERE BorrowingRecordID = @BorrowingRecordID
                             LIMIT 1;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BorrowingRecordID", (object)BorrowingRecordID ?? DBNull.Value);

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

        public static int? AddNewBorrowingRecord(int? MemberID, int? BookCopyID, DateTime? BorrowingDate,
            DateTime? DueDate, DateTime? ActualReturnDate)
        {
            int? BorrowingRecordID = null;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO BorrowingRecords (MemberID,BookCopyID,BorrowingDate,DueDate,ActualReturnDate)
                            VALUES (@MemberID,@BookCopyID,@BorrowingDate,@DueDate,@ActualReturnDate)
                            RETURNING BorrowingRecordID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@MemberID", (object)MemberID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@BookCopyID", (object)BookCopyID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@BorrowingDate", (object)BorrowingDate ?? DBNull.Value);
                        command.Parameters.AddWithValue("@DueDate", (object)DueDate ?? DBNull.Value);
                        command.Parameters.AddWithValue("@ActualReturnDate", (object)ActualReturnDate ?? DBNull.Value);

                        object InsertedRowID = command.ExecuteScalar();

                        if (InsertedRowID != null && int.TryParse(InsertedRowID.ToString(), out int InsertedID))
                            BorrowingRecordID = InsertedID;
                        else
                            BorrowingRecordID = null;
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
                BorrowingRecordID = null;
            }
            return BorrowingRecordID;
        }

        public static bool UpdateBorrowingRecordInfo(int? BorrowingRecordID, int? MemberID,
            int? BookCopyID, DateTime? BorrowingDate, DateTime? DueDate,
            DateTime? ActualReturnDate)
        {
            int rowsAffected = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE BorrowingRecords
                            SET 
                            MemberID = @MemberID,
                            BookCopyID = @BookCopyID,
                            BorrowingDate = @BorrowingDate,
                            DueDate = @DueDate,
                            ActualReturnDate = @ActualReturnDate
                            WHERE BorrowingRecordID = @BorrowingRecordID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BorrowingRecordID", (object)BorrowingRecordID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@MemberID", (object)MemberID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@BookCopyID", (object)BookCopyID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@BorrowingDate", (object)BorrowingDate ?? DBNull.Value);
                        command.Parameters.AddWithValue("@DueDate", (object)DueDate ?? DBNull.Value);
                        command.Parameters.AddWithValue("@ActualReturnDate", (object)ActualReturnDate ?? DBNull.Value);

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

        public static bool DeleteBorrowingRecord(int? BorrowingRecordID)
        {
            int rowsAffected = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"DELETE FROM BorrowingRecords
                              WHERE BorrowingRecordID = @BorrowingRecordID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BorrowingRecordID", (object)BorrowingRecordID ?? DBNull.Value);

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

        public static DataTable GetAllBorrowingRecords()
        {
            DataTable Datatable = new DataTable();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = _BorrowingsSelect + ";";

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

        public static DataTable GetMemberBorrowingRecords(int? MemberID)
        {
            DataTable Datatable = new DataTable();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = _BorrowingsSelect + @"
                                    WHERE Members.MemberID = @MemberID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@MemberID", (object)MemberID ?? DBNull.Value);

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

        public static DataTable GetBookCopyBorrowingRecords(int? BookCopyID)
        {
            DataTable Datatable = new DataTable();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = _BorrowingsSelect + @"
                                    WHERE BookCopies.BookCopyID = @BookCopyID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BookCopyID", (object)BookCopyID ?? DBNull.Value);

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

        public static bool ReturnBorrowedBook(int? BorrowingRecordID)
        {
            int rowsAffected = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE BorrowingRecords
                            SET 
                            ActualReturnDate = @ActualReturnDate
                            WHERE BorrowingRecordID = @BorrowingRecordID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BorrowingRecordID", (object)BorrowingRecordID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@ActualReturnDate", DateTime.Now);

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

        public static int GetBorrowingsCount()
        {
            int count = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT COUNT(*) FROM BorrowingRecords 
                                     WHERE ActualReturnDate IS NULL;";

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

        public static int GetReturnsCount()
        {
            int count = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT COUNT(*) FROM BorrowingRecords 
                                     WHERE ActualReturnDate IS NOT NULL;";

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
