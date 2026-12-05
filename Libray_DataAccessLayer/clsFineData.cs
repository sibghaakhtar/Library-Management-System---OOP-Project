using Library_Utility;
using Libray_DataAccessLayer;
using Npgsql;
using System;
using System.Data;

namespace Library_DataAccessLayer
{
    public class clsFineData
    {
        // double? from the business layer -> decimal for the NUMERIC(10,2) column
        private static object FineAmountToDb(double? FineAmount)
        {
            return FineAmount.HasValue ? (object)Convert.ToDecimal(FineAmount.Value) : DBNull.Value;
        }

        public static bool GetFineInfoByID(int? FineID, ref int? MemberID, ref int? BorrowingRecordID,
            ref short? NumberOfLateDays, ref double? FineAmount, ref bool? PaymentStatus)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT * 
                            FROM Fines 
                            WHERE FineID = @FineID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FineID", (object)FineID ?? DBNull.Value);

                        using (NpgsqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                IsFound = true;

                                MemberID = (reader["MemberID"] != DBNull.Value) ? (int?)reader["MemberID"] : null;
                                BorrowingRecordID = (reader["BorrowingRecordID"] != DBNull.Value) ? (int?)reader["BorrowingRecordID"] : null;
                                NumberOfLateDays = (reader["NumberOfLateDays"] != DBNull.Value) ? (short?)reader["NumberOfLateDays"] : null;

                                if (reader["FineAmount"] != DBNull.Value)
                                    FineAmount = Convert.ToDouble(reader["FineAmount"]);
                                else
                                    FineAmount = null;

                                PaymentStatus = (reader["PaymentStatus"] != DBNull.Value) ? (bool?)reader["PaymentStatus"] : null;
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

        public static bool IsFineExist(int? FineID)
        {
            bool IsFound = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT 1 
                             FROM Fines
                             WHERE FineID = @FineID
                             LIMIT 1;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FineID", (object)FineID ?? DBNull.Value);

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

        public static int? AddNewFine(int? MemberID, int? BorrowingRecordID, short? NumberOfLateDays,
            double? FineAmount, bool? PaymentStatus)
        {
            int? FineID = null;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO Fines (MemberID,BorrowingRecordID,NumberOfLateDays,FineAmount,PaymentStatus)
                            VALUES (@MemberID,@BorrowingRecordID,@NumberOfLateDays,@FineAmount,@PaymentStatus)
                            RETURNING FineID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@MemberID", (object)MemberID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@BorrowingRecordID", (object)BorrowingRecordID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@NumberOfLateDays", (object)NumberOfLateDays ?? DBNull.Value);
                        command.Parameters.AddWithValue("@FineAmount", FineAmountToDb(FineAmount));
                        command.Parameters.AddWithValue("@PaymentStatus", (object)PaymentStatus ?? DBNull.Value);

                        object InsertedRowID = command.ExecuteScalar();

                        if (InsertedRowID != null && int.TryParse(InsertedRowID.ToString(), out int InsertedID))
                            FineID = InsertedID;
                        else
                            FineID = null;
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
                FineID = null;
            }
            return FineID;
        }

        public static bool UpdateFineInfo(int? FineID, int? MemberID, int? BorrowingRecordID, short? NumberOfLateDays,
            double? FineAmount, bool? PaymentStatus)
        {
            int rowsAffected = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE Fines
                            SET 
                            MemberID = @MemberID,
                            BorrowingRecordID = @BorrowingRecordID,
                            NumberOfLateDays = @NumberOfLateDays,
                            FineAmount = @FineAmount,
                            PaymentStatus = @PaymentStatus
                            WHERE FineID = @FineID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FineID", (object)FineID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@MemberID", (object)MemberID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@BorrowingRecordID", (object)BorrowingRecordID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@NumberOfLateDays", (object)NumberOfLateDays ?? DBNull.Value);
                        command.Parameters.AddWithValue("@FineAmount", FineAmountToDb(FineAmount));
                        command.Parameters.AddWithValue("@PaymentStatus", (object)PaymentStatus ?? DBNull.Value);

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

        public static bool DeleteFine(int? FineID)
        {
            int rowsAffected = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"DELETE FROM Fines
                              WHERE FineID = @FineID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FineID", (object)FineID ?? DBNull.Value);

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

        public static DataTable GetAllFines()
        {
            DataTable Datatable = new DataTable();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    // PaymentStatus is boolean: compare with TRUE, not 1.
                    string query = @"SELECT FineID AS ""Fine ID"", MemberID AS ""Member ID"", BorrowingRecordID AS ""Borrowing ID"",
                                    NumberOfLateDays AS ""Number Of Late Days"", FineAmount AS ""Fine Amount"",
                                    CASE 
                                        WHEN PaymentStatus = TRUE THEN 'Paid'
                                        ELSE 'Not Paid'
                                    END AS ""Payment Status""
                                    FROM Fines;";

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

        public static DataTable GetMemberFines(int? MemberID)
        {
            DataTable Datatable = new DataTable();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT FineID AS ""Fine ID"", MemberID AS ""Member ID"", BorrowingRecordID AS ""Borrowing ID"",
                                    NumberOfLateDays AS ""Number Of Late Days"", FineAmount AS ""Fine Amount"",
                                    CASE 
                                        WHEN PaymentStatus = TRUE THEN 'Paid'
                                        ELSE 'Not Paid'
                                    END AS ""Payment Status""
                                    FROM Fines
                                    WHERE MemberID = @MemberID;";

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

        public static bool Pay(int? FineID)
        {
            int rowsAffected = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE Fines
                            SET 
                            PaymentStatus = @PaymentStatus
                            WHERE FineID = @FineID;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FineID", (object)FineID ?? DBNull.Value);
                        command.Parameters.AddWithValue("@PaymentStatus", true);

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
