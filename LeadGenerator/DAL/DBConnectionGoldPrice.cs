using LeadGenerator.Helpers;
using LeadGenerator.Models.Generics;
using Microsoft.Extensions.Options;
using MySqlConnector;
using System.Data;

namespace GoldPrice.DAL
{
    public class DBConnectionGoldPrice
    {
        private readonly AppSettings _settings;
        private DataSet ds = new DataSet();
        private string _connectionString;
        private int? rowsAffected;

        public DBConnectionGoldPrice(IOptions<AppSettings> options)
        {
            _settings = options.Value;
            _connectionString = $"Server={_settings.ServerAddress};Port={_settings.Port};Database={_settings.InitialCatalog2};Uid={_settings.UserName};Pwd={_settings.Password};";
            //_connectionString = $"Server=mysql.railway.internal;Port=3306;Database=railway;Uid=root;Pwd=uWrjsbwYtHqvbfzudguogirPakpjeOoZ;"; // used for railway hosting
        }

        public DataSet ReadData(string txtSql, List<ParamDB> parameters, ref bool blSuccess, ref string message)
        {
            try
            {
                // 1. Create the connection object inside a 'using' statement.
                // This ensures the connection closes automatically even if your code crashes.
                using (MySqlConnection? connection = new MySqlConnection(_connectionString))
                {
                    try
                    {
                        // 2. Open the connection
                        connection.Open();

                        using (MySqlCommand? cmd = new MySqlCommand(txtSql, connection))
                        {
                            cmd.Parameters.AddRange(parameters.Select(s => new MySqlParameter() { ParameterName = s.Name, Value = s.Value }).ToArray());

                            using (MySqlDataAdapter? adapter = new MySqlDataAdapter(cmd))
                            {
                                ds = new DataSet();
                                adapter.Fill(ds);
                            }
                        }

                        blSuccess = true;
                        message = "";
                    }
                    catch (MySqlException ex)
                    {
                        // Handle specific MySQL connection errors (wrong password, server down, etc.)
                        blSuccess = false;
                        message = ex.Message;
                    }
                    catch (Exception ex)
                    {
                        // Handle any other general errors
                        blSuccess = false;
                        message = ex.Message;
                    }
                    // 3. The connection automatically closes right here when exiting the using block
                }
            }
            catch (Exception ex)
            {
                blSuccess = false;
                message = ex.Message;
            }

            return ds;
        }

        public void InsertRecordWithId(string txtSql, List<ParamDB> parameters, ref bool blSuccess, ref string message, ref object? lastInsertedId)
        {
            try
            {
                // 1. Create the connection object inside a 'using' statement.
                // This ensures the connection closes automatically even if your code crashes.
                using (MySqlConnection? connection = new MySqlConnection(_connectionString))
                {
                    try
                    {
                        // 2. Open the connection
                        connection.Open();

                        using (MySqlCommand? cmd = new MySqlCommand(txtSql, connection))
                        {
                            cmd.Parameters.AddRange(parameters.Select(s => new MySqlParameter() { ParameterName = s.Name, Value = s.Value }).ToArray());

                            lastInsertedId = cmd.ExecuteScalar();
                            if (lastInsertedId == null)
                            {
                                blSuccess = false;
                                message = $"{Constants.ZeroRowsAffected}";
                                return;
                            }
                        }

                        blSuccess = true;
                        message = "";
                        return;
                    }
                    catch (MySqlException ex)
                    {
                        // Handle specific MySQL connection errors (wrong password, server down, etc.)
                        blSuccess = false;
                        message = ex.Message;
                        return;
                    }
                    catch (Exception ex)
                    {
                        // Handle any other general errors
                        blSuccess = false;
                        message = ex.Message;
                        return;
                    }
                    // 3. The connection automatically closes right here when exiting the using block
                }
            }
            catch (Exception ex)
            {
                blSuccess = false;
                message = ex.Message;
                return;
            }
        }

        public void UpdateInsertRecord(string txtSql, List<ParamDB> parameters, ref bool blSuccess, ref string message, ref int affectedRows)
        {
            try
            {
                // 1. Create the connection object inside a 'using' statement.
                // This ensures the connection closes automatically even if your code crashes.
                using (MySqlConnection? connection = new MySqlConnection(_connectionString))
                {
                    try
                    {
                        // 2. Open the connection
                        connection.Open();

                        using (MySqlCommand? cmd = new MySqlCommand(txtSql, connection))
                        {
                            cmd.Parameters.AddRange(parameters.Select(s => new MySqlParameter() { ParameterName = s.Name, Value = s.Value }).ToArray());

                            affectedRows = cmd.ExecuteNonQuery();
                        }

                        blSuccess = true;
                        message = "";
                        return;
                    }
                    catch (MySqlException ex)
                    {
                        // Handle specific MySQL connection errors (wrong password, server down, etc.)
                        blSuccess = false;
                        message = ex.Message;
                        return;
                    }
                    catch (Exception ex)
                    {
                        // Handle any other general errors
                        blSuccess = false;
                        message = ex.Message;
                        return;
                    }
                    // 3. The connection automatically closes right here when exiting the using block
                }
            }
            catch (Exception ex)
            {
                blSuccess = false;
                message = ex.Message;
                return;
            }
        }

        public async Task<(bool chkSuccess, string message)> SetGoldQuote(decimal price, decimal dailyOpenPrice, DateTime updatedAt)
        {
            await using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();
            await using var tx = await conn.BeginTransactionAsync();

            try
            {
                DateTime utcUpdatedAt = DateTime.SpecifyKind(updatedAt, DateTimeKind.Utc);

                const string updateGoldSpotPriceSql = "UPDATE gold_spot_price " +
                    "SET price = @price, " +
                    "daily_open_price = @daily_open_price, " +
                    "last_updated = @last_updated;";

                await using var cmd = new MySqlCommand(updateGoldSpotPriceSql, conn, tx);
                cmd.Parameters.Add("@price", MySqlDbType.Decimal).Value = price;
                cmd.Parameters.AddWithValue("@daily_open_price", MySqlDbType.Decimal).Value = dailyOpenPrice;
                cmd.Parameters.Add("@last_updated", MySqlDbType.DateTime).Value = utcUpdatedAt;
                await cmd.ExecuteNonQueryAsync();

                // Truncate api.UpdatedAt to the start of the UTC hour (e.g., 2026-12-25 14:00:00)
                DateTime utcTick = DateTime.SpecifyKind(updatedAt, DateTimeKind.Utc);
                DateTime hourBucketUtc = new DateTime(
                    utcTick.Year,
                    utcTick.Month,
                    utcTick.Day,
                    utcTick.Hour,
                    0,
                    0,
                    DateTimeKind.Utc
                );

                const string upsertHourlySql = @"
    INSERT INTO gold_price_hourly (hour_bucket, open_price, high_price, low_price, close_price, updated_at)
    VALUES (@hourBucket, @price, @price, @price, @price, @updatedAt)
    ON DUPLICATE KEY UPDATE
        high_price  = GREATEST(high_price, @price),
        low_price   = LEAST(low_price, @price),
        close_price = @price,
        updated_at  = @updatedAt;";

                await using var upsertCmd = new MySqlCommand(upsertHourlySql, conn, tx);
                upsertCmd.Parameters.Add("@hourBucket", MySqlDbType.DateTime).Value = hourBucketUtc;
                upsertCmd.Parameters.Add("@price", MySqlDbType.Decimal).Value = price;
                upsertCmd.Parameters.Add("@updatedAt", MySqlDbType.DateTime).Value = utcUpdatedAt;
                await upsertCmd.ExecuteNonQueryAsync();

                await tx.CommitAsync();
                return (Constants.BlSuccess, "");
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return (Constants.BlError, ex.Message);
            }
        }
    }
}
