using GoldPrice.Models.Generic;
using System.Text.Json.Serialization;

namespace GoldPrice.Models.Metal
{
    public class GetGoldPriceRequest
    {
        [JsonPropertyOrder(0)]
        [JsonPropertyName("request")]
        public GoldPriceRequest Request { get => _request; set => _request = value; }
        private GoldPriceRequest _request = new GoldPriceRequest() { };

        // Used for the price intended to convert to, ex: display gold price in usd, then baseCurrency is USD
        [JsonPropertyOrder(1)]
        [JsonPropertyName("baseCurrency")]
        public string BaseCurrency { get => _baseCurrency; set => _baseCurrency = value; }
        private string _baseCurrency = "";

        // Used for the currency we want to convert its value, ex: display gold price in usd, then currency is Xau
        [JsonPropertyOrder(2)]
        [JsonPropertyName("currency")]
        public string Currency { get => _currency; set => _currency = value; }
        private string _currency = "";
    }
}
