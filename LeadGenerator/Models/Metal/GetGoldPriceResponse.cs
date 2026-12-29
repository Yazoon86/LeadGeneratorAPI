using GoldPrice.Models.Currencies;
using GoldPrice.Models.Generic;
using System.Text.Json.Serialization;

namespace GoldPrice.Models.Metal
{
    public class GetGoldPriceResponse
    {
        [JsonPropertyOrder(0)]
        [JsonPropertyName("response")]
        public GoldPriceResponse Response { get => _response; set => _response = value; }
        private GoldPriceResponse _response = new GoldPriceResponse() { };

        [JsonPropertyOrder(1)]
        [JsonPropertyName("goldQuote")]
        public GoldQuote GoldQuote { get => _goldQuote; set => _goldQuote = value; }
        private GoldQuote _goldQuote = new GoldQuote() { };

        [JsonPropertyOrder(2)]
        [JsonPropertyName("currency")]
        public Currency Currency { get => _currency; set => _currency = value; }
        private Currency _currency = new Currency() { };

        [JsonPropertyOrder(3)]
        [JsonPropertyName("karats")]
        public List<GoldKaratPrice> Karats { get => _karats; set => _karats = value; }
        private List<GoldKaratPrice> _karats = new List<GoldKaratPrice>() { };
    }
}
