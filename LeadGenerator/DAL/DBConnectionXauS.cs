using LeadGenerator.Helpers;
using LeadGenerator.Models.Generics;
using Microsoft.Extensions.Options;
using MySqlConnector;
using System.Data;

namespace LeadGenerator.DAL
{
    public class DBConnectionXauS
    {
        private readonly AppSettings _settings;
        private DataSet ds = new DataSet();
        private string _connectionString;
        private int? rowsAffected;

        public DBConnectionXauS(IOptions<AppSettings> options)
        {
            _settings = options.Value;
            _connectionString = $"Server={_settings.ServerAddress};Port={_settings.Port};Database={_settings.InitialCatalog};Uid={_settings.UserName};Pwd={_settings.Password};SslMode=VerifyFull;";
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
    }
}