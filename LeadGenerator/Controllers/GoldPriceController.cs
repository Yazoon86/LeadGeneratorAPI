using GoldPrice.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Data;
using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using LeadGenerator.Models.Generics;
using GoldPrice.Models.Metal;
using GoldPrice.Models.Currencies;
using LeadGenerator.Helpers;
using GoldPrice.Models.Generic;
using LeadGenerator.Models.Syndicate;

namespace GoldPrice.Controllers
{
    [Route("[Controller]")]
    public class GoldPriceController : Controller
    {
        private readonly AppSettings _settings;
        private readonly HttpClient _httpClient;
        private readonly DBConnectionGoldPrice _connection;

        private static readonly TimeZoneInfo NyZone = GetNewYorkTimeZone();

        private static TimeZoneInfo GetNewYorkTimeZone()
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
            }
            catch (TimeZoneNotFoundException)
            {
                try
                {
                    return TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
                }
                catch (TimeZoneNotFoundException)
                {
                    // Fallback for minimal Linux containers missing tzdata (handles US EST/EDT automatically)
                    var est = TimeSpan.FromHours(-5);
                    var dstDelta = TimeSpan.FromHours(1);
                    var startRule = TimeZoneInfo.TransitionTime.CreateFloatingDateRule(new DateTime(1, 1, 1, 2, 0, 0), 3, 2, DayOfWeek.Sunday);
                    var endRule = TimeZoneInfo.TransitionTime.CreateFloatingDateRule(new DateTime(1, 1, 1, 2, 0, 0), 11, 1, DayOfWeek.Sunday);
                    var rule = TimeZoneInfo.AdjustmentRule.CreateAdjustmentRule(DateTime.MinValue.Date, DateTime.MaxValue.Date, dstDelta, startRule, endRule);
                    return TimeZoneInfo.CreateCustomTimeZone("America/New_York", est, "Eastern Time", "EST", "EDT", new[] { rule });
                }
            }
        }

        //private static readonly TimeZoneInfo NyZone = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
        private static DateOnly GetTradingSessionDate(DateTime utcTime)
        {
            DateTime utc = DateTime.SpecifyKind(utcTime, DateTimeKind.Utc);
            DateTime nyTime = TimeZoneInfo.ConvertTimeFromUtc(utc, NyZone);

            // Subtract 17 hours so the 5:00 PM (17:00) NY rollover aligns with midnight (00:00)
            return DateOnly.FromDateTime(nyTime.AddHours(-17));
        }

        public GoldPriceController(IOptions<AppSettings> options, HttpClient httpClient, DBConnectionGoldPrice connection)
        {
            _settings = options.Value;
            _httpClient = httpClient;
            _connection = connection;
        }

        [HttpPost]
        [Route("getGoldPrice")]
        public async Task<IActionResult> GetGoldPrice([FromBody] GetGoldPriceRequest request)
        {
            bool chkSuccess = false;
            string message = "";
            GoldSpotPrice? goldSpotPriceDB = null;
            GoldQuote? goldQuote = null;
            Currency? currency = null;
            List<GoldKaratPrice>? karats = null;

            try
            {
                // 1. Read gold_spot_price from MySQL
                string txtSql = "SELECT price, " +
                    "daily_open_price, " +
                    "last_updated " +
                    "FROM gold_spot_price " +
                    "LIMIT 1; " +
                    "SELECT currency_id, " +
                    "currency_code, " +
                    "currency_symbol, " +
                    "currency_exchange_rate, " +
                    "currency_decimal_places, " +
                    "currency_is_active, " +
                    "ct_full_name " +
                    "FROM currency INNER JOIN currency_translation " +
                    "ON currency.currency_id = currency_translation.ct_currency_id " +
                    "INNER JOIN language " +
                    "ON language.language_id = currency_translation.ct_language_id " +
                    "WHERE currency_code = @currency_code " +
                    "AND language_code = @language_code;";

                DataSet ds = _connection.ReadData(txtSql, new List<ParamDB>() {
                    new ParamDB(){
                        Name = "@currency_code",
                        Value    = "USD"
                        //Value    = request.BaseCurrency
                    },
                    new ParamDB(){
                        Name = "@language_code",
                        Value    = request.Request.LanguageCode
                    }
                }, ref chkSuccess, ref message);

                if (!chkSuccess)
                {
                    return Error();
                }

                if (ds.Tables.Count < 2)
                {
                    message = Constants.WrongTableCount + $": {ds.Tables.Count}";
                    return Error();
                }

                if (ds.Tables[0].Rows.Count == 0)
                {
                    message = Constants.NoRecords;
                    return Error();
                }

                currency = new Currency()
                {
                    CurrencyId = Convert.ToInt64(ds.Tables[1].Rows[0]["currency_id"]),
                    CurrencyCode = Convert.ToString(ds.Tables[1].Rows[0]["currency_code"]) ?? "",
                    CurrencySymbol = Convert.ToString(ds.Tables[1].Rows[0]["currency_symbol"]) ?? "",
                    CurrencyExchangeRate = Convert.ToDecimal(ds.Tables[1].Rows[0]["currency_exchange_rate"]),
                    CurrencyDecimalPlaces = Convert.ToByte(ds.Tables[1].Rows[0]["currency_decimal_places"]),
                    CurrencyIsActive = Convert.ToBoolean(ds.Tables[1].Rows[0]["currency_is_active"]),
                };

                goldSpotPriceDB = new GoldSpotPrice()
                {
                    Price = Convert.ToDecimal(ds.Tables[0].Rows[0]["price"]),
                    DailyOpenPrice = Convert.ToDecimal(ds.Tables[0].Rows[0]["daily_open_price"]),
                    LastUpdated = Convert.ToDateTime(ds.Tables[0].Rows[0]["last_updated"]),
                };

                decimal oztPrice;
                // 2. API Pre-Call Check, no need to call API if these predicates succeed
                if (goldSpotPriceDB.Price > 0 && goldSpotPriceDB.DailyOpenPrice > 0 && !IsMarketOpen(DateTime.UtcNow))
                {
                    oztPrice = goldSpotPriceDB.Price;
                    goldQuote = new GoldQuote()
                    {
                        Bid = (goldSpotPriceDB.Price - Constants.SpotPriceShift).ToString($"N{currency.CurrencyDecimalPlaces}", CultureInfo.InvariantCulture),
                        Ask = (goldSpotPriceDB.Price + Constants.SpotPriceShift).ToString($"N{currency.CurrencyDecimalPlaces}", CultureInfo.InvariantCulture),
                        Change = (goldSpotPriceDB.Price - goldSpotPriceDB.DailyOpenPrice).ToString($"N{currency.CurrencyDecimalPlaces}", CultureInfo.InvariantCulture),
                        ChangePercent = (((goldSpotPriceDB.Price - goldSpotPriceDB.DailyOpenPrice) / goldSpotPriceDB.DailyOpenPrice) * 100m).ToString($"N{currency.CurrencyDecimalPlaces}", CultureInfo.InvariantCulture) + "%",
                        LastUpdated = DateTime.SpecifyKind(goldSpotPriceDB.LastUpdated, DateTimeKind.Utc).ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)
                        //LastUpdated = Convert.ToDateTime(goldSpotPriceDB.LastUpdated, CultureInfo.InvariantCulture).ToString("dd-MMM HH:mm", CultureInfo.InvariantCulture)
                    };

                    karats = GetGKtPrices(oztPrice, request.BaseCurrency, Constants.WeightUnitIdGram, ref message);
                    if (!string.IsNullOrWhiteSpace(message))
                    {
                        message = message + ": GET_GOLD_KARAT_PRICES";
                        return Error();
                    }

                    message = "";
                    return Success();
                }

                // 3. Fetch live spot price from gold-api.com
                _httpClient.DefaultRequestHeaders.Accept.Clear();
                _httpClient.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/json"));

                var uri = new Uri($"{_settings.GoldAPIURI}/{request.Currency}/USD");
                //var uri = new Uri($"{_settings.GoldAPIURI}/{request.Currency}/{request.BaseCurrency}");
                var response = await _httpClient.GetAsync(uri);

                response.EnsureSuccessStatusCode();
                string goldApiStr = await response.Content.ReadAsStringAsync();
                GoldApiResponse? goldApiResponse = JsonSerializer.Deserialize<GoldApiResponse>(goldApiStr);

                if (goldApiResponse == null)
                {
                    message = "GOLD_API_RESPONSE_IS_NULL";
                    return Error();
                }

                // 4. Stale Tick Check
                bool isDbInitialized = goldSpotPriceDB.Price > 0m && goldSpotPriceDB.DailyOpenPrice > 0m;

                // Return the existing DB row if the DB is already initialized AND EITHER:
                //   (a) the API tick is older than or identical to what we already saved, OR
                //   (b) the API tick's timestamp falls inside a CLOSED market hour
                if (isDbInitialized && (goldApiResponse.UpdatedAt.UtcDateTime <= goldSpotPriceDB.LastUpdated || !IsMarketOpen(goldApiResponse.UpdatedAt.UtcDateTime)))
                {
                    oztPrice = goldSpotPriceDB.Price;
                    goldQuote = new GoldQuote()
                    {
                        Bid = (goldSpotPriceDB.Price - Constants.SpotPriceShift).ToString($"N{currency.CurrencyDecimalPlaces}", CultureInfo.InvariantCulture),
                        Ask = (goldSpotPriceDB.Price + Constants.SpotPriceShift).ToString($"N{currency.CurrencyDecimalPlaces}", CultureInfo.InvariantCulture),
                        Change = (goldSpotPriceDB.Price - goldSpotPriceDB.DailyOpenPrice).ToString($"N{currency.CurrencyDecimalPlaces}", CultureInfo.InvariantCulture),
                        ChangePercent = (((goldSpotPriceDB.Price - goldSpotPriceDB.DailyOpenPrice) / goldSpotPriceDB.DailyOpenPrice) * 100m).ToString($"N{currency.CurrencyDecimalPlaces}", CultureInfo.InvariantCulture) + "%",
                        LastUpdated = DateTime.SpecifyKind(goldSpotPriceDB.LastUpdated, DateTimeKind.Utc).ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)
                        //LastUpdated = Convert.ToDateTime(goldSpotPriceDB.LastUpdated, CultureInfo.InvariantCulture).ToString("dd-MMM HH:mm", CultureInfo.InvariantCulture)
                    };

                    karats = GetGKtPrices(oztPrice, request.BaseCurrency, Constants.WeightUnitIdGram, ref message);
                    if (!string.IsNullOrWhiteSpace(message))
                    {
                        message = message + ": GET_GOLD_KARAT_PRICES";
                        return Error();
                    }

                    message = "";
                    return Success();
                }

                DateOnly dbSessionDate = GetTradingSessionDate(goldSpotPriceDB.LastUpdated);
                DateOnly apiSessionDate = GetTradingSessionDate(goldApiResponse.UpdatedAt.UtcDateTime);

                bool isNewSession = (goldSpotPriceDB.DailyOpenPrice <= 0m) || (apiSessionDate > dbSessionDate);
                decimal dailyOpenPrice = isNewSession ? goldApiResponse.Price : goldSpotPriceDB.DailyOpenPrice;
                decimal changeAmount = goldApiResponse.Price - dailyOpenPrice;
                decimal changePercent = (changeAmount / dailyOpenPrice) * 100m;

                var result = await _connection.SetGoldQuote(goldApiResponse.Price, dailyOpenPrice, goldApiResponse.UpdatedAt.UtcDateTime);
                if (!result.chkSuccess)
                {
                    oztPrice = goldSpotPriceDB.Price;
                    // todo resolve bug here dividebyzero, it occurrs when _connection.SetGoldQuote fails
                    goldQuote = new GoldQuote()
                    {
                        Bid = (goldSpotPriceDB.Price - Constants.SpotPriceShift).ToString($"N{currency.CurrencyDecimalPlaces}", CultureInfo.InvariantCulture),
                        Ask = (goldSpotPriceDB.Price + Constants.SpotPriceShift).ToString($"N{currency.CurrencyDecimalPlaces}", CultureInfo.InvariantCulture),
                        Change = (goldSpotPriceDB.Price - goldSpotPriceDB.DailyOpenPrice).ToString($"N{currency.CurrencyDecimalPlaces}", CultureInfo.InvariantCulture),
                        ChangePercent = (((goldSpotPriceDB.Price - goldSpotPriceDB.DailyOpenPrice) / goldSpotPriceDB.DailyOpenPrice) * 100m).ToString($"N{currency.CurrencyDecimalPlaces}", CultureInfo.InvariantCulture) + "%",
                        LastUpdated = DateTime.SpecifyKind(goldSpotPriceDB.LastUpdated, DateTimeKind.Utc).ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)
                        //LastUpdated = Convert.ToDateTime(goldSpotPriceDB.LastUpdated, CultureInfo.InvariantCulture).ToString("dd-MMM HH:mm", CultureInfo.InvariantCulture)
                    };

                    string getGKtPricesMessage = "";
                    karats = GetGKtPrices(oztPrice, request.BaseCurrency, Constants.WeightUnitIdGram, ref getGKtPricesMessage);
                    if (!string.IsNullOrWhiteSpace(getGKtPricesMessage))
                    {
                        getGKtPricesMessage = getGKtPricesMessage + ": GET_GOLD_KARAT_PRICES";
                        return Error();
                    }

                    message = result.message + ";" + getGKtPricesMessage;
                    return Error();
                }

                oztPrice = goldApiResponse.Price;
                goldQuote = new GoldQuote()
                {
                    Bid = (goldApiResponse.Price - Constants.SpotPriceShift).ToString($"N{currency.CurrencyDecimalPlaces}", CultureInfo.InvariantCulture),
                    Ask = (goldApiResponse.Price + Constants.SpotPriceShift).ToString($"N{currency.CurrencyDecimalPlaces}", CultureInfo.InvariantCulture),
                    Change = changeAmount.ToString($"N{currency.CurrencyDecimalPlaces}", CultureInfo.InvariantCulture),
                    ChangePercent = ((changeAmount / dailyOpenPrice) * 100m).ToString($"N{currency.CurrencyDecimalPlaces}", CultureInfo.InvariantCulture) + "%",
                    LastUpdated = DateTime.SpecifyKind(goldApiResponse.UpdatedAt.UtcDateTime, DateTimeKind.Utc).ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)
                    //LastUpdated = Convert.ToDateTime(goldApiResponse.UpdatedAt.UtcDateTime, CultureInfo.InvariantCulture).ToString("dd-MMM HH:mm", CultureInfo.InvariantCulture)
                };

                karats = GetGKtPrices(oztPrice, request.BaseCurrency, Constants.WeightUnitIdGram, ref message);
                if (!string.IsNullOrWhiteSpace(message))
                {
                    message = message + ": GET_GOLD_KARAT_PRICES";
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
                return Ok(new GetGoldPriceResponse()
                {
                    Response = new GoldPriceResponse()
                    {
                        Status = Constants.BlSuccess,
                        Message = message
                    },
                    GoldQuote = goldQuote,
                    Currency = currency,
                    Karats = karats
                });
            }

            IActionResult Error()
            {
                return Ok(new GetGoldPriceResponse()
                {
                    Response = new GoldPriceResponse()
                    {
                        Status = Constants.BlError,
                        Message = message
                    },
                    GoldQuote = goldQuote != null ? goldQuote : new GoldQuote()
                    {
                        Bid = "0.00",
                        Ask = "0.00",
                        Change = "0.00",
                        ChangePercent = "0.00%"
                    },
                    Currency = currency != null ? currency : new Currency()
                    {
                        CurrencyId = 0,
                        CurrencyCode = "",
                        CurrencySymbol = "",
                        CurrencyExchangeRate = 0.00M,
                        CurrencyDecimalPlaces = 0,
                        CurrencyIsActive = false
                    },
                    Karats = karats != null ? karats : new List<GoldKaratPrice>() { }
                });
            }
        }

        [HttpPost]
        [Route("getGoldPriceDB")]
        public async Task<IActionResult> GetGoldPriceDB([FromBody] GetGoldPriceRequest request)
        {
            bool chkSuccess = false;
            string message = "";
            GoldSpotPrice? goldSpotPriceDB = null;
            GoldQuote? goldQuote = null;
            Currency? currency = null;
            List<GoldKaratPrice>? karats = null;

            try
            {
                string txtSql = "SELECT price, " +
                    "daily_open_price, " +
                    "last_updated " +
                    "FROM gold_spot_price " +
                    "LIMIT 1; " +
                    "SELECT currency_id, " +
                    "currency_code, " +
                    "currency_symbol, " +
                    "currency_exchange_rate, " +
                    "currency_decimal_places, " +
                    "currency_is_active, " +
                    "ct_full_name " +
                    "FROM currency INNER JOIN currency_translation " +
                    "ON currency.currency_id = currency_translation.ct_currency_id " +
                    "INNER JOIN language " +
                    "ON language.language_id = currency_translation.ct_language_id " +
                    "WHERE currency_code = @currency_code " +
                    "AND language_code = @language_code;";

                DataSet ds = _connection.ReadData(txtSql, new List<ParamDB>() {
                    new ParamDB(){
                        Name = "@currency_code",
                        Value    = "USD"
                        //Value    = request.BaseCurrency
                    },
                    new ParamDB(){
                        Name = "@language_code",
                        Value    = request.Request.LanguageCode
                    }
                }, ref chkSuccess, ref message);

                if (!chkSuccess)
                {
                    return Error();
                }

                if (ds.Tables.Count < 2)
                {
                    message = Constants.WrongTableCount + $": {ds.Tables.Count}";
                    return Error();
                }

                if (ds.Tables[0].Rows.Count == 0)
                {
                    message = Constants.NoRecords;
                    return Error();
                }

                currency = new Currency()
                {
                    CurrencyId = Convert.ToInt64(ds.Tables[1].Rows[0]["currency_id"]),
                    CurrencyCode = Convert.ToString(ds.Tables[1].Rows[0]["currency_code"]) ?? "",
                    CurrencySymbol = Convert.ToString(ds.Tables[1].Rows[0]["currency_symbol"]) ?? "",
                    CurrencyExchangeRate = Convert.ToDecimal(ds.Tables[1].Rows[0]["currency_exchange_rate"]),
                    CurrencyDecimalPlaces = Convert.ToByte(ds.Tables[1].Rows[0]["currency_decimal_places"]),
                    CurrencyIsActive = Convert.ToBoolean(ds.Tables[1].Rows[0]["currency_is_active"]),
                };

                goldSpotPriceDB = new GoldSpotPrice()
                {
                    Price = Convert.ToDecimal(ds.Tables[0].Rows[0]["price"]),
                    DailyOpenPrice = Convert.ToDecimal(ds.Tables[0].Rows[0]["daily_open_price"]),
                    LastUpdated = Convert.ToDateTime(ds.Tables[0].Rows[0]["last_updated"]),
                };

                decimal oztPrice = goldSpotPriceDB.Price;
                goldQuote = new GoldQuote()
                {
                    Bid = (goldSpotPriceDB.Price - Constants.SpotPriceShift).ToString($"N{currency.CurrencyDecimalPlaces}", CultureInfo.InvariantCulture),
                    Ask = (goldSpotPriceDB.Price + Constants.SpotPriceShift).ToString($"N{currency.CurrencyDecimalPlaces}", CultureInfo.InvariantCulture),
                    Change = (goldSpotPriceDB.Price - goldSpotPriceDB.DailyOpenPrice).ToString($"N{currency.CurrencyDecimalPlaces}", CultureInfo.InvariantCulture),
                    ChangePercent = (((goldSpotPriceDB.Price - goldSpotPriceDB.DailyOpenPrice) / goldSpotPriceDB.DailyOpenPrice) * 100m).ToString($"N{currency.CurrencyDecimalPlaces}", CultureInfo.InvariantCulture) + "%",
                    LastUpdated = DateTime.SpecifyKind(goldSpotPriceDB.LastUpdated, DateTimeKind.Utc).ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)
                    //LastUpdated = Convert.ToDateTime(goldSpotPriceDB.LastUpdated, CultureInfo.InvariantCulture).ToString("dd-MMM HH:mm", CultureInfo.InvariantCulture)
                };

                karats = GetGKtPrices(oztPrice, request.BaseCurrency, Constants.WeightUnitIdGram, ref message);
                if (!string.IsNullOrWhiteSpace(message))
                {
                    message = message + ": GET_GOLD_KARAT_PRICES";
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
                return Ok(new GetGoldPriceResponse()
                {
                    Response = new GoldPriceResponse()
                    {
                        Status = Constants.BlSuccess,
                        Message = message
                    },
                    GoldQuote = goldQuote,
                    Currency = currency,
                    Karats = karats
                });
            }

            IActionResult Error()
            {
                return Ok(new GetGoldPriceResponse()
                {
                    Response = new GoldPriceResponse()
                    {
                        Status = Constants.BlError,
                        Message = message
                    },
                    GoldQuote = goldQuote != null ? goldQuote : new GoldQuote()
                    {
                        Bid = "0.00",
                        Ask = "0.00",
                        Change = "0.00",
                        ChangePercent = "0.00%"
                    },
                    Currency = currency != null ? currency : new Currency()
                    {
                        CurrencyId = 0,
                        CurrencyCode = "",
                        CurrencySymbol = "",
                        CurrencyExchangeRate = 0.00M,
                        CurrencyDecimalPlaces = 0,
                        CurrencyIsActive = false
                    },
                    Karats = karats != null ? karats : new List<GoldKaratPrice>() { }
                });
            }
        }

        private bool IsMarketOpen(DateTime utcTime)
        {
            utcTime = new DateTime(utcTime.Year, utcTime.Month, utcTime.Day, utcTime.Hour, 0, 0, DateTimeKind.Utc);
            DateTime nyTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, NyZone);

            // 1. Saturday: Closed all day
            if (nyTime.DayOfWeek == DayOfWeek.Saturday)
                return false;

            // 2. Sunday: Closed before 6:00 PM (18:00) NY time
            if (nyTime.DayOfWeek == DayOfWeek.Sunday)
                return nyTime.Hour >= 18;

            // 3. Friday: Closed starting at 5:00 PM (17:00) NY time
            if (nyTime.DayOfWeek == DayOfWeek.Friday)
                return nyTime.Hour < 17;

            // 4. Monday - Thursday: Closed during daily 5:00 PM - 6:00 PM (17:00 - 17:59) maintenance break
            if (nyTime.Hour == 17)
                return false;

            return true;
        }

        List<GoldKaratPrice> GetGKtPrices(decimal oztPriceUSD, string baseCurrency, long weightUnitId, ref string message)
        {
            try
            {
                bool chkSuccess = false;

                string txtSql = "SELECT gk_name, " +
                    "gk_purity " +
                    "FROM gold_karat " +
                    "WHERE gk_active = @gk_active;";
                DataSet ds = _connection.ReadData(txtSql, new List<ParamDB>() { new ParamDB() { Name = "@gk_active", Value = true } }, ref chkSuccess, ref message);
                if (!chkSuccess)
                {
                    message = message + ": GET_GOLD_KARATS";
                    return new List<GoldKaratPrice>() { };
                }

                if (ds.Tables.Count == 0)
                {
                    message = Constants.NoTables + ": GET_GOLD_KARATS";
                    return new List<GoldKaratPrice>() { };
                }

                if (ds.Tables[0].Rows.Count == 0)
                {
                    message = Constants.NoRecords + ": GET_GOLD_KARATS";
                    return new List<GoldKaratPrice>() { };
                }

                List<GoldKarat> goldKarats = ds.Tables[0].Rows.Cast<DataRow>().Select(s => new GoldKarat()
                {
                    GKtName = Convert.ToString(s["gk_name"]) ?? "",
                    GKtPurity = Convert.ToDecimal(s["gk_purity"])
                }).ToList();

                txtSql = "SELECT ur_ratio " +
                    "FROM unit_ratio " +
                    "WHERE ur_id = @ur_id;";
                ds = new DataSet();
                ds = _connection.ReadData(txtSql, new List<ParamDB>() { new ParamDB() { Name = "@ur_id", Value = weightUnitId } }, ref chkSuccess, ref message);
                if (!chkSuccess)
                {
                    message = message + ": GET_UNIT_RATIO";
                    return new List<GoldKaratPrice>() { };
                }

                if (ds.Tables.Count == 0)
                {
                    message = Constants.NoTables + ": GET_UNIT_RATIO";
                    return new List<GoldKaratPrice>() { };
                }

                if (ds.Tables[0].Rows.Count == 0)
                {
                    message = Constants.NoRecords + ": GET_UNIT_RATIO";
                    return new List<GoldKaratPrice>() { };
                }

                decimal unitRatio = Convert.ToDecimal(ds.Tables[0].Rows[0]["ur_ratio"]);

                txtSql = "SELECT currency_exchange_rate, " +
                    "currency_decimal_places," +
                    "currency_is_active " +
                    "FROM currency " +
                    "WHERE currency_code = @currency_code;";
                ds = new DataSet();
                ds = _connection.ReadData(txtSql, new List<ParamDB>() { new ParamDB() { Name = "@currency_code", Value = baseCurrency } }, ref chkSuccess, ref message);
                if (!chkSuccess)
                {
                    message = message + ": GET_CURRNECY;";
                    return new List<GoldKaratPrice>() { };
                }

                if (ds.Tables.Count == 0)
                {
                    message = Constants.NoTables + ": GET_CURRNECY";
                    return new List<GoldKaratPrice>() { };
                }

                if (ds.Tables[0].Rows.Count == 0)
                {
                    message = Constants.NoRecords + ": GET_CURRNECY";
                    return new List<GoldKaratPrice>() { };
                }

                bool currencyActive = Convert.ToBoolean(ds.Tables[0].Rows[0]["currency_is_active"]);
                if (!currencyActive)
                {
                    message = $"BASE_CURRENCY_NOT_ACTIVE: {baseCurrency}";
                    return new List<GoldKaratPrice>() { };
                }

                decimal exchangeRate = Convert.ToDecimal(ds.Tables[0].Rows[0]["currency_exchange_rate"]);
                byte decimalPlaces = Convert.ToByte(ds.Tables[0].Rows[0]["currency_decimal_places"]);

                message = "";
                return goldKarats.Select(s => new GoldKaratPrice()
                {
                    GKt = s.GKtName,
                    Bid = ((1.0M * unitRatio * s.GKtPurity * (oztPriceUSD - Constants.SpotPriceShift)) * exchangeRate).ToString($"N{decimalPlaces}", CultureInfo.InvariantCulture), //Final Value = [Input Weight] * unit_ratio * purity_ratio * [Live Troy Ounce Price Bid]
                    Ask = ((1.0M * unitRatio * s.GKtPurity * (oztPriceUSD + Constants.SpotPriceShift)) * exchangeRate).ToString($"N{decimalPlaces}", CultureInfo.InvariantCulture) //Final Value = [Input Weight] * unit_ratio * purity_ratio * [Live Troy Ounce Price Ask]
                }).ToList();
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return new List<GoldKaratPrice>() { };
            }
        }

        [HttpPost]
        [Route("getSyndicatePrices")]
        public IActionResult GetSyndicatePrices([FromBody] GoldPriceRequest request)
        {
            bool chkSuccess = false;
            string message = "";
            List<SyndicatePriceBrief>? syndicatePrices = null;

            try
            {
                string txtSql = "SELECT syndicate_karat_name, " +
                    "syndicate_price_bid, " +
                    "syndicate_price_ask," +
                    "syndicate_price_last_updated " +
                    "FROM syndicate_karat INNER JOIN syndicate_price " +
                    "ON syndicate_karat.syndicate_karat_id = syndicate_price.syndicate_price_syndicate_karat " +
                    "WHERE syndicate_karat_active = @syndicate_karat_active " +
                    "AND syndicate_price_last_updated = (SELECT MAX(syndicate_price_last_updated) FROM syndicate_price) " +
                    "ORDER BY syndicate_karat_order ASC;";
                DataSet ds = _connection.ReadData(txtSql, new List<ParamDB>() { new ParamDB() { Name = "@syndicate_karat_active", Value = true } },
                    ref chkSuccess, ref message);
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

                syndicatePrices = ds.Tables[0].Rows.Cast<DataRow>().Select(s => new SyndicatePriceBrief()
                {
                    SyndicateKaratName = Convert.ToString(s["syndicate_karat_name"]) ?? "",
                    SyndicatePriceBid = Convert.ToDecimal(s["syndicate_price_bid"]).ToString("N3"),
                    SyndicatePriceAsk = Convert.ToDecimal(s["syndicate_price_ask"]).ToString("N3"),
                    SyndicatePriceLastUpdated = DateTime.SpecifyKind(Convert.ToDateTime(s["syndicate_price_last_updated"]), DateTimeKind.Utc).ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)
                }).ToList();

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
                return Ok(new GetSyndicatePricesResponse()
                {
                    Response = new GoldPriceResponse()
                    {
                        Status = Constants.BlSuccess,
                        Message = message
                    },
                    SyndicatePrices = syndicatePrices ?? new List<SyndicatePriceBrief>()
                });
            }

            IActionResult Error()
            {
                return Ok(new GetSyndicatePricesResponse()
                {
                    Response = new GoldPriceResponse()
                    {
                        Status = Constants.BlError,
                        Message = message
                    },
                    SyndicatePrices = new List<SyndicatePriceBrief>()
                });
            }
        }
    }
}

