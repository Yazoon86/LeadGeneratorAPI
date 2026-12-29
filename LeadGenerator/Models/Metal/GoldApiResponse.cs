using System.Text.Json.Serialization;

namespace GoldPrice.Models.Metal
{
    public class GoldApiResponse
    {
        [JsonPropertyOrder(0)]
        [JsonPropertyName("currency")]
        public string Currency { get => _currency; set => _currency = value; }
        private string _currency = "";

        [JsonPropertyOrder(1)]
        [JsonPropertyName("currencySymbol")]
        public string CurrencySymbol { get => _currencySymbol; set => _currencySymbol = value; }
        private string _currencySymbol = "";

        [JsonPropertyOrder(2)]
        [JsonPropertyName("exchangeRate")]
        public decimal ExchangeRate { get => _exchangeRate; set => _exchangeRate = value; }
        private decimal _exchangeRate = 0.00M;

        [JsonPropertyOrder(3)]
        [JsonPropertyName("name")]
        public string Name { get => _name; set => _name = value; }
        private string _name = "";

        [JsonPropertyOrder(4)]
        [JsonPropertyName("price")]
        public decimal Price { get => _price; set => _price = value; }
        private decimal _price = 0.00M;

        [JsonPropertyOrder(5)]
        [JsonPropertyName("symbol")]
        public string Symbol { get => _symbol; set => _symbol = value; }
        private string _symbol = "";

        [JsonPropertyOrder(6)]
        [JsonPropertyName("updatedAt")]
        public DateTimeOffset UpdatedAt { get => _updatedAt; set => _updatedAt = value; }
        private DateTimeOffset _updatedAt;

        [JsonPropertyOrder(7)]
        [JsonPropertyName("updatedAtReadable")]
        public string UpdatedAtReadable { get => _updatedAtReadable; set => _updatedAtReadable = value; }
        private string _updatedAtReadable = "";
    }
}
