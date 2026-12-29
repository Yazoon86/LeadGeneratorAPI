using System.Text.Json.Serialization;

namespace LeadGenerator.Models.Syndicate
{
    public class SyndicatePriceBrief
    {
        [JsonPropertyOrder(0)]
        [JsonPropertyName("syndicateKaratName")]
        public string SyndicateKaratName { get => _syndicateKaratName; set => _syndicateKaratName = value; }
        private string _syndicateKaratName = "";

        [JsonPropertyOrder(1)]
        [JsonPropertyName("syndicatePriceBid")]
        public string SyndicatePriceBid { get => _syndicatePriceBid; set => _syndicatePriceBid = value; }
        private string _syndicatePriceBid = "0.000";

        [JsonPropertyOrder(2)]
        [JsonPropertyName("syndicatePriceAsk")]
        public string SyndicatePriceAsk { get => _syndicatePriceAsk; set => _syndicatePriceAsk = value; }
        private string _syndicatePriceAsk = "0.000";

        [JsonPropertyOrder(3)]
        [JsonPropertyName("syndicatePriceLastUpdated")]
        public string SyndicatePriceLastUpdated { get => _syndicatePriceLastUpdated; set => _syndicatePriceLastUpdated = value; }
        private string _syndicatePriceLastUpdated = "";
    }
}
