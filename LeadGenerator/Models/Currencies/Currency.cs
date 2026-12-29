using System.Text.Json.Serialization;

namespace GoldPrice.Models.Currencies
{
    public class Currency
    {
        [JsonPropertyOrder(0)]
        [JsonPropertyName("currencyId")]
        public long CurrencyId { get => _currencyId; set => _currencyId = value; }
        private long _currencyId;

        [JsonPropertyOrder(1)]
        [JsonPropertyName("currencyCode")]
        public string CurrencyCode { get => _currencyCode; set => _currencyCode = value; }
        private string _currencyCode = "";

        [JsonPropertyOrder(2)]
        [JsonPropertyName("currencySymbol")]
        public string CurrencySymbol { get => _currencySymbol; set => _currencySymbol = value; }
        private string _currencySymbol = "";

        [JsonPropertyOrder(3)]
        [JsonPropertyName("currencyExchangeRate")]
        public decimal CurrencyExchangeRate { get => _currencyExchangeRate; set => _currencyExchangeRate = value; }
        private decimal _currencyExchangeRate = 0.00M;

        [JsonPropertyOrder(4)]
        [JsonPropertyName("currencyDecimalPlaces")]
        public byte CurrencyDecimalPlaces { get => _currencyDecimalPlaces; set => _currencyDecimalPlaces = value; }
        private byte _currencyDecimalPlaces = 0;

        [JsonPropertyOrder(5)]
        [JsonPropertyName("currencyIsActive")]
        public bool CurrencyIsActive { get => _currencyIsActive; set => _currencyIsActive = value; }
        private bool _currencyIsActive = false;
    }
}
