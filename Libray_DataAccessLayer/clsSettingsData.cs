using Library_Utility;
using Libray_DataAccessLayer;
using Npgsql;
using System;
using System.Data;

namespace Library_DataAccessLayer
{
    public class clsSettingsData
    {
        public static void GetSettingsInfo(ref byte? DefaultBorrowDays, ref float? DefaultFinePerDay)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT * FROM Settings;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        using (NpgsqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // SMALLINT replaces tinyint, so Convert.ToByte is used instead of a direct (byte) cast.
                                DefaultBorrowDays = (reader["DefaultBorrowDays"] != DBNull.Value) ? (byte?)Convert.ToByte(reader["DefaultBorrowDays"]) : null;

                                DefaultFinePerDay = (reader["DefaultFinePerDay"] != DBNull.Value) ? (float?)Convert.ToSingle(reader["DefaultFinePerDay"]) : null;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                clsErrorLogger.LogError(ex);
            }
        }

        public static bool UpdateSettingsInfo(byte? DefaultBorrowDays, float? DefaultFinePerDay)
        {
            int rowsAffected = 0;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE Settings
                            SET 
                            DefaultFinePerDay = @DefaultFinePerDay
                            WHERE DefaultBorrowDays = @DefaultBorrowDays;";

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@DefaultBorrowDays",
                            DefaultBorrowDays.HasValue ? (object)(short)DefaultBorrowDays.Value : DBNull.Value);

                        command.Parameters.AddWithValue("@DefaultFinePerDay",
                            DefaultFinePerDay.HasValue ? (object)Convert.ToDecimal(DefaultFinePerDay.Value) : DBNull.Value);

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

        public static DataTable GetAllSettings()
        {
            DataTable Datatable = new DataTable();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(clsDataAccessSettings.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT DefaultBorrowDays AS ""DefaultBorrowDays"",
                                    DefaultFinePerDay AS ""DefaultFinePerDay""
                                    FROM Settings;";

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
