using LeadGenerator.DAL;
using LeadGenerator.Helpers;
using LeadGenerator.Models.Contact;
using LeadGenerator.Models.Generics;
using MetalAPI.Models.Generics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Data;
using System.Globalization;
using System.Runtime.Intrinsics.Arm;

namespace LeadGenerator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LeadGeneratorController : ControllerBase
    {
        private readonly AppSettings _settings;
        private readonly DBConnectionXauS _connection;

        public LeadGeneratorController(IOptions<AppSettings> options, DBConnectionXauS connection)
        {
            _settings = options.Value;
            _connection = connection;
        }

        [HttpPost]
        [Route("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            bool chkSuccess = false;
            string message = "";
            string storeAlias = "";
            string storeRegisteredName = "";

            try
            {
                string txtSQL = "SELECT store_alias," +
                    "store_registered_name " +
                    "FROM store " +
                    "WHERE store_email = @store_email " +
                    "AND store_password = @store_password;";

                List<ParamDB> parameters = new List<ParamDB>() {
                    new ParamDB() { Name = "@store_email", Value = request.StoreEmail },
                    new ParamDB() { Name = "@store_password", Value = request.StorePassword } };

                DataSet ds = _connection.ReadData(txtSQL, parameters, ref chkSuccess, ref message);
                if (!chkSuccess)
                {
                    return Error();
                }

                if (ds.Tables.Count == 0)
                {
                    message = Constants.NoTables;
                    return Error();
                }

                if (ds.Tables[0].Rows.Count == 0)
                {
                    message = Constants.NoRecords;
                    return Error();
                }

                storeAlias = Convert.ToString(ds.Tables[0].Rows[0]["store_alias"]) ?? "";
                storeRegisteredName = Convert.ToString(ds.Tables[0].Rows[0]["store_registered_name"]) ?? "";

                message = "";
                return Success();
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Error();
            }

            IActionResult Success()
            {
                return Ok(new LoginResponse()
                {
                    Response = new XauSResponse()
                    {
                        Status = Constants.BlSuccess,
                        Message = message
                    },
                    StoreAlias = storeAlias,
                    StoreRegisteredName = storeRegisteredName
                });
            }
            IActionResult Error()
            {
                return Ok(new LoginResponse()
                {
                    Response = new XauSResponse()
                    {
                        Status = Constants.BlError,
                        Message = message
                    },
                    StoreAlias = "",
                    StoreRegisteredName = ""
                });
            }
        }

        [HttpPost]
        [Route("changePassword")]
        public IActionResult changePassword([FromBody] ChangePasswordRequest request)
        {
            bool chkSuccess = false;
            string message = "";

            try
            {
                string txtSQL = "SELECT store_password " +
                    "FROM store " +
                    "WHERE store_alias = @store_alias;";
                List<ParamDB> parameters = new List<ParamDB>() { new ParamDB() { Name = "@store_alias", Value = request.StoreAlias } };
                DataSet ds = _connection.ReadData(txtSQL, parameters, ref chkSuccess, ref message);
                if (!chkSuccess)
                {
                    return Error();
                }

                if (ds.Tables.Count == 0)
                {
                    message = Constants.NoTables;
                    return Error();
                }

                if (ds.Tables[0].Rows.Count == 0)
                {
                    message = Constants.NoRecords;
                    return Error();
                }

                string delimiterValidation = "";
                string _currentPassword = Convert.ToString(ds.Tables[0].Rows[0]["store_password"]) ?? "";
                if (!_currentPassword.Equals(request.CurrentPassword))
                {
                    message = $"{message}{delimiterValidation}WRONG_CURRENT_PASSWORD";
                    delimiterValidation = ";";
                }

                if (!request.NewPassword.Equals(request.ConfirmPassword))
                {
                    message = $"{message}{delimiterValidation}NEW_CONFIRM_MISMATCH";
                    delimiterValidation = ";";
                }

                if (!string.IsNullOrWhiteSpace(message))
                {
                    return Error();
                }

                txtSQL = "UPDATE store " +
                    "SET store_password = @store_password " +
                    "WHERE store_alias = @store_alias;";
                parameters = new List<ParamDB>() {
                    new ParamDB(){Name = "@store_password", Value = request.NewPassword},
                    new ParamDB(){Name = "@store_alias", Value = request.StoreAlias},
                };

                int affectedRows = 0;
                _connection.UpdateInsertRecord(txtSQL, parameters, ref chkSuccess, ref message, ref affectedRows);
                if (!chkSuccess)
                {
                    return Error();
                }

                if (affectedRows < 1)
                {
                    message = Constants.ZeroRowsAffected;
                    return Error();
                }

                message = "";
                return Success();
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Error();
            }

            IActionResult Success()
            {
                return Ok(new XauSResponse() { Status = Constants.BlSuccess, Message = message });
            }

            IActionResult Error()
            {
                return Ok(new XauSResponse() { Status = Constants.BlError, Message = message });
            }
        }

        [HttpPost]
        [Route("addContact")]
        public IActionResult AddContact([FromBody] Contact contact)
        {
            bool chkSuccess = false;
            string message = "";

            try
            {
                string validationDelimiter = "";
                if (string.IsNullOrWhiteSpace(contact.ContactFullName))
                {
                    message = $"{message}{validationDelimiter}CONTACT_NAME_REQUIRED";
                    validationDelimiter = ";";
                }
                if (string.IsNullOrWhiteSpace(contact.ContactTelNo))
                {
                    message = $"{message}{validationDelimiter}CONTACT_TEL_REQUIRED";
                    validationDelimiter = ";";
                }
                if (!string.IsNullOrWhiteSpace(message))
                {
                    return Error();
                }

                string txtSQL = $"SELECT store_id " +
                    $"FROM store " +
                    $"WHERE store_alias = @store_alias;";

                DataSet ds = _connection.ReadData(txtSQL, new List<ParamDB>() {
                    new ParamDB(){
                        Name = $"@store_alias",
                        Value = contact.ContactStore
                    }}, ref chkSuccess, ref message);

                if (!chkSuccess)
                {
                    message = $"GetStoreId: {message}";
                    return Error();
                }

                if (ds.Tables.Count == 0)
                {
                    message = $"GetStoreId: {Constants.NoTables}";
                    return Error();
                }

                if (ds.Tables[0].Rows.Count == 0)
                {
                    message = $"GetStoreId: {Constants.NoRecords}";
                    return Error();
                }

                long storeId = Convert.ToInt64(ds.Tables[0].Rows[0]["store_id"]);

                txtSQL = "INSERT INTO contact(contact_store, contact_full_name, contact_tel_no) " +
                    "VALUES(@contact_store, @contact_full_name, @contact_tel_no);";

                int rowsAffected = 0;
                _connection.UpdateInsertRecord(txtSQL, new List<ParamDB>() {
                    new ParamDB() {
                        Name = $"@contact_store",
                        Value = storeId
                    },
                    new ParamDB() {
                        Name = $"@contact_full_name",
                        Value = contact.ContactFullName
                    },
                    new ParamDB() {
                        Name = $"@contact_tel_no",
                        Value = contact.ContactTelNo
                    }}, ref chkSuccess, ref message, ref rowsAffected);

                if (!chkSuccess)
                {
                    return Error();
                }

                if (rowsAffected < 1)
                {
                    message = $"NoRowsAffected: {message}";
                    return Error();
                }

                message = "";
                return Success();
            }
            catch (Exception ex)
            {

                message = ex.Message;
                return Error();
            }

            IActionResult Success()
            {
                return Ok(new XauSResponse()
                {
                    Status = Constants.BlSuccess,
                    Message = message
                });
            }
            IActionResult Error()
            {
                return Ok(new XauSResponse()
                {
                    Status = Constants.BlError,
                    Message = message
                });
            }
        }

        [HttpPost]
        [Route("getContacts")]
        public IActionResult GetContacts([FromBody] GetContactsByBusinessRequest request)
        {
            bool chkSuccess = false;
            string message = "";
            List<Contact> contacts = new List<Contact>() { };

            try
            {
                string txtSQL = "SELECT contact_full_name, " +
                    "contact_tel_no " +
                    "FROM contact INNER JOIN store " +
                    "ON contact.contact_store = store.store_id " +
                    "WHERE store_alias = @contact_store;";
                List<ParamDB> parameters = new List<ParamDB>() { new ParamDB() { Name = "@contact_store", Value = request.StoreAlias } };

                DataSet ds = _connection.ReadData(txtSQL, parameters, ref chkSuccess, ref message);
                if (!chkSuccess)
                {
                    return Error();
                }

                if (ds.Tables.Count == 0)
                {
                    message = Constants.NoTables;
                    return Error();
                }

                if (ds.Tables[0].Rows.Count == 0)
                {
                    message = Constants.NoRecords;
                    return Error();
                }

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    contacts.Add(new Contact()
                    {
                        ContactStore = request.StoreAlias,
                        ContactFullName = Convert.ToString(ds.Tables[0].Rows[i]["contact_full_name"]) ?? "",
                        ContactTelNo = Convert.ToString(ds.Tables[0].Rows[i]["contact_tel_no"]) ?? "",
                    });
                }

                message = "";
                return Success();
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Error();
            }

            IActionResult Success()
            {
                return Ok(new GetContactsByBusinessResponse()
                {
                    Response = new XauSResponse() { Status = Constants.BlSuccess, Message = message },
                    Contacts = contacts
                });
            }

            IActionResult Error()
            {
                return Ok(new GetContactsByBusinessResponse()
                {
                    Response = new XauSResponse() { Status = Constants.BlError, Message = message },
                    Contacts = new List<Contact>() { }
                });
            }
        }
    }
}
