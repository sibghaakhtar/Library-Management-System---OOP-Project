using Library_Utility;
using Libray_DataAccessLayer;
using Npgsql;
using System;
using System.Data;

namespace Library_DataAccessLayer
{
    public class clsBookData
    {
        public static bool GetBookInfoByID(int? BookID, ref string Title,
            ref string ISBN, ref int? GenreID, ref string AdditionalDetails, ref int? AuthorID,
            ref DateTime? PublicationDate, ref string BookImagePath)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT * 
                            FROM Books 
                            WHERE BookID = @BookID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BookID", (object)BookID ?? DBNull.Value);

                        using (NpgsqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                IsFound = true;

                                Title = (reader["Title"] != DBNull.Value) ? (string)reader["Title"] : null;
                                ISBN = (reader["ISBN"] != DBNull.Value) ? (string)reader["ISBN"] : null;
                                GenreID = (reader["GenreID"] != DBNull.Value) ? (int?)reader["GenreID"] : null;
                                AdditionalDetails = (reader["AdditionalDetails"] != DBNull.Value) ? (string)reader["AdditionalDetails"] : null;
                                AuthorID = (reader["AuthorID"] != DBNull.Value) ? (int?)reader["AuthorID"] : null;
                                PublicationDate = (reader["PublicationDate"] != DBNull.Value) ? (DateTime?)reader["PublicationDate"] : null;
                                BookImagePath = (reader["BookImagePath"] != DBNull.Value) ? (string)reader["BookImagePath"] : null;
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

        public static bool GetBookInfoByISBN(string ISBN, ref int? BookID, ref string Title,
            ref int? GenreID, ref string AdditionalDetails, ref int? AuthorID,
            ref DateTime? PublicationDate, ref string BookImagePath)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT * 
                            FROM Books 
                            WHERE ISBN = @ISBN;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ISBN", (object)ISBN ?? DBNull.Value);

                        using (NpgsqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                IsFound = true;

                                BookID = (reader["BookID"] != DBNull.Value) ? (int?)reader["BookID"] : null;
                                Title = (reader["Title"] != DBNull.Value) ? (string)reader["Title"] : null;
                                GenreID = (reader["GenreID"] != DBNull.Value) ? (int?)reader["GenreID"] : null;
                                AdditionalDetails = (reader["AdditionalDetails"] != DBNull.Value) ? (string)reader["AdditionalDetails"] : null;
                                AuthorID = (reader["AuthorID"] != DBNull.Value) ? (int?)reader["AuthorID"] : null;
                                PublicationDate = (reader["PublicationDate"] != DBNull.Value) ? (DateTime?)reader["PublicationDate"] : null;
                                BookImagePath = (reader["BookImagePath"] != DBNull.Value) ? (string)reader["BookImagePath"] : null;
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

        public static bool IsBookExist(int? BookID)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT 1 
                             FROM Books
                             WHERE BookID = @BookID
                             LIMIT 1;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BookID", (object)BookID ?? DBNull.Value);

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

        public static bool IsBookExistByTitle(string Title)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT 1 
                             FROM Books
                             WHERE Title = @Title
                             LIMIT 1;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Title", (object)Title ?? DBNull.Value);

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

        public static bool IsBookExistByISBN(string ISBN)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT 1 
                             FROM Books
                             WHERE ISBN = @ISBN
                             LIMIT 1;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ISBN", (object)ISBN ?? DBNull.Value);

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

        public static int? AddNewBook(string Title, string ISBN, int? GenreID,
            string AdditionalDetails, int? AuthorID,
            DateTime? PublicationDate, string BookImagePath)
        {
            int? BookID = null;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO Books (Title,ISBN,GenreID,AdditionalDetails,AuthorID,PublicationDate,BookImagePath)
                            VALUES (@Title,@ISBN,@GenreID,@AdditionalDetails,@AuthorID,@PublicationDate,@BookImagePath)
                            RETURNING BookID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Title", (object)Title ?? DBNull.Value);
                        command.Parameters.AddWithValue("@ISBN", (object)ISBN ?? DBNull.Value);
                        command.Parameters.AddWithValue("@GenreID", (object)GenreID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@AdditionalDetails", (object)AdditionalDetails ?? DBNull.Value);
                        command.Parameters.AddWithValue("@AuthorID", (object)AuthorID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@PublicationDate", (object)PublicationDate ?? DBNull.Value);
                        command.Parameters.AddWithValue("@BookImagePath", (object)BookImagePath ?? DBNull.Value);

                        object InsertedRowID = command.ExecuteScalar();

                        if (InsertedRowID != null && int.TryParse(InsertedRowID.ToString(), out int InsertedID))
                            BookID = InsertedID;
                        else
                            BookID = null;
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
                BookID = null;
            }
            return BookID;
        }

        public static bool UpdateBookInfo(int? BookID, string Title,
            string ISBN, int? GenreID, string AdditionalDetails,
            int? AuthorID,
            DateTime? PublicationDate, string BookImagePath)
        {
            int rowsAffected = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE Books
                            SET 
                            Title = @Title,
                            ISBN = @ISBN,
                            GenreID = @GenreID,
                            AdditionalDetails = @AdditionalDetails,
                            AuthorID = @AuthorID,
                            PublicationDate = @PublicationDate,
                            BookImagePath = @BookImagePath
                            WHERE BookID = @BookID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BookID", (object)BookID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Title", (object)Title ?? DBNull.Value);
                        command.Parameters.AddWithValue("@ISBN", (object)ISBN ?? DBNull.Value);
                        command.Parameters.AddWithValue("@GenreID", (object)GenreID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@AdditionalDetails", (object)AdditionalDetails ?? DBNull.Value);
                        command.Parameters.AddWithValue("@AuthorID", (object)AuthorID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@PublicationDate", (object)PublicationDate ?? DBNull.Value);
                        command.Parameters.AddWithValue("@BookImagePath", (object)BookImagePath ?? DBNull.Value);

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

        public static bool DeleteBook(int? BookID)
        {
            int rowsAffected = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"DELETE FROM Books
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
            return rowsAffected != 0;
        }

        public static DataTable GetAllBooks()
        {
            DataTable Datatable = new DataTable();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    // Quantity is cast to int (COUNT returns bigint in PostgreSQL).
                    string query = @"SELECT Books.BookID AS ""Book ID"", Books.Title AS ""Title"", Books.ISBN AS ""ISBN"",
                                    Authors.FullName AS ""Author"", Genres.GenreName AS ""Genre"",
                                    (SELECT COUNT(BookCopies.BookCopyID) FROM BookCopies WHERE BookCopies.BookID = Books.BookID)::int AS ""Quantity"",
                                    Books.PublicationDate AS ""Publication Date"", Books.AdditionalDetails AS ""Additional Details""
                                    FROM Books
                                    INNER JOIN Authors ON Books.AuthorID = Authors.AuthorID
                                    INNER JOIN Genres ON Books.GenreID = Genres.GenreID;";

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

        public static DataTable GetAllAvailableBooksForMember(int? MemberID)
        {
            DataTable Datatable = new DataTable();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    // AvailabilityStatus is a boolean column: compare with TRUE, not 1.
                    string query = @"SELECT Books.BookID AS ""BookID"" FROM Books
                                    WHERE Books.BookID NOT IN 
                                    (SELECT BookCopies.BookID FROM BorrowingRecords
                                    INNER JOIN BookCopies ON BorrowingRecords.BookCopyID = BookCopies.BookCopyID
                                    WHERE BorrowingRecords.ActualReturnDate IS NULL AND BorrowingRecords.MemberID = @MemberID) 
                                    AND (SELECT COUNT(*) FROM BookCopies WHERE BookCopies.BookID = Books.BookID AND BookCopies.AvailabilityStatus = TRUE) <> 0;";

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

        public static bool IsMemberHasActiveBorrowingForBook(int? BookID, int? MemberID)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT 1
                                    FROM BorrowingRecords
                                    INNER JOIN BookCopies ON BorrowingRecords.BookCopyID = BookCopies.BookCopyID
                                    WHERE BorrowingRecords.MemberID = @MemberID AND BookCopies.BookID = @BookID AND
                                    BorrowingRecords.ActualReturnDate IS NULL
                                    LIMIT 1;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BookID", (object)BookID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@MemberID", (object)MemberID ?? DBNull.Value);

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

        public static int GetBooksCountPerStatus(byte AvailabilityStatus)
        {
            int booksCount = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT COUNT(*) FROM BookCopies
                                    WHERE AvailabilityStatus = @AvailabilityStatus;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        // The column is boolean, so the byte (0/1) coming from the business layer becomes a bool.
                        command.Parameters.AddWithValue("@AvailabilityStatus", AvailabilityStatus != 0);

                        object result = command.ExecuteScalar();

                        if (result != null && int.TryParse(result.ToString(), out int Count))
                        {
                            booksCount = Count;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
            }
            return booksCount;
        }

        public static int GetBooksCount()
        {
            int count = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT COUNT(*) FROM Books;";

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
