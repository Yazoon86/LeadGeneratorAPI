using System.Text.Json.Serialization;

namespace GoldPrice.Models.Metal
{
    public class GoldKaratPrice
    {
        [JsonPropertyOrder(0)]
        [JsonPropertyName("gkt")]
        public string GKt { get => _gkt; set => _gkt = value; }
        private string _gkt = "";

        [JsonPropertyOrder(1)]
        [JsonPropertyName("bid")]
        public string Bid { get => _bid; set => _bid = value; }
        private string _bid = "0.00";

        [JsonPropertyOrder(2)]
        [JsonPropertyName("ask")]
        public string Ask { get => _ask; set => _ask = value; }
        private string _ask = "0.00";
    }
}
