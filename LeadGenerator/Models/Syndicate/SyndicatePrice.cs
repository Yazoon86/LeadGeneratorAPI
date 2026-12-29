using System.Text.Json.Serialization;

namespace LeadGenerator.Models.Syndicate
{
    public class SyndicatePrice
    {
        [JsonPropertyOrder(0)]
        [JsonPropertyName("syndicatePriceId")]
        public long SyndicatePriceId { get => _syndicatePriceId; set => _syndicatePriceId = value; }
        private long _syndicatePriceId;

        [JsonPropertyOrder(1)]
        [JsonPropertyName("syndicatePriceSyndicateKarat")]
        public long SyndicatePriceSyndicateKarat { get => _syndicatePriceSyndicateKarat; set => _syndicatePriceSyndicateKarat = value; }
        private long _syndicatePriceSyndicateKarat;

        [JsonPropertyOrder(2)]
        [JsonPropertyName("syndicatePriceBid")]
        public decimal SyndicatePriceBid { get => _syndicatePriceBid; set => _syndicatePriceBid = value; }
        private decimal _syndicatePriceBid;

        [JsonPropertyOrder(3)]
        [JsonPropertyName("syndicatePriceAsk")]
        public decimal SyndicatePriceAsk { get => _syndicatePriceAsk; set => _syndicatePriceAsk = value; }
        private decimal _syndicatePriceAsk;

        [JsonPropertyOrder(4)]
        [JsonPropertyName("syndicatePriceLastUpdated")]
        public DateTime SyndicatePriceLastUpdated { get => _syndicatePriceLastUpdated; set => _syndicatePriceLastUpdated = value; }
        private DateTime _syndicatePriceLastUpdated;
    }
}
