using System.Text.Json.Serialization;

namespace GoldPrice.Models.Metal
{
    public class GoldQuote
    {
        [JsonPropertyOrder(0)]
        [JsonPropertyName("bid")]
        public string Bid { get => _bid; set => _bid = value; }
        private string _bid = "";

        [JsonPropertyOrder(1)]
        [JsonPropertyName("ask")]
        public string Ask { get => _ask; set => _ask = value; }
        private string _ask = "";

        [JsonPropertyOrder(2)]
        [JsonPropertyName("change")]
        public string Change { get => _change; set => _change = value; }
        private string _change = "";

        [JsonPropertyOrder(2)]
        [JsonPropertyName("changePercent")]
        public string ChangePercent { get => _changePercent; set => _changePercent = value; }
        private string _changePercent = "";

        [JsonPropertyOrder(3)]
        [JsonPropertyName("lastUpdated")]
        public string LastUpdated { get => _lastUpdated; set => _lastUpdated = value; }
        private string _lastUpdated = "";
    }
}
