using System.Text.Json.Serialization;

namespace LeadGenerator.Models.Syndicate
{
    public class SyndicateKarat
    {
        [JsonPropertyOrder(0)]
        [JsonPropertyName("syndicateKaratId")]
        public long SyndicateKaratId { get => _syndicateKaratId; set => _syndicateKaratId = value; }
        private long _syndicateKaratId;

        [JsonPropertyOrder(1)]
        [JsonPropertyName("syndicateKaratName")]
        public string SyndicateKaratName { get => _syndicateKaratName; set => _syndicateKaratName = value; }
        private string _syndicateKaratName = "";

        [JsonPropertyOrder(2)]
        [JsonPropertyName("syndicateKaratUnitType")]
        public string SyndicateKaratUnitType { get => _syndicateKaratUnitType; set => _syndicateKaratUnitType = value; }
        private string _syndicateKaratUnitType = "";

        [JsonPropertyOrder(3)]
        [JsonPropertyName("syndicateKaratWeight")]
        public decimal SyndicateKaratWeight { get => _syndicateKaratWeight; set => _syndicateKaratWeight = value; }
        private decimal _syndicateKaratWeight;

        [JsonPropertyOrder(4)]
        [JsonPropertyName("syndicateKaratItemType")]
        public string SyndicateKaratItemType { get => _syndicateKaratItemType; set => _syndicateKaratItemType = value; }
        private string _syndicateKaratItemType = "";

        [JsonPropertyOrder(5)]
        [JsonPropertyName("syndicateKaratPurityType")]
        public long? SyndicateKaratPurityType { get => _syndicateKaratPurityType; set => _syndicateKaratPurityType = value; }
        private long? _syndicateKaratPurityType = null;

        [JsonPropertyOrder(6)]
        [JsonPropertyName("syndicateKaratOrder")]
        public byte SyndicateKaratOrder { get => _syndicateKaratOrder; set => _syndicateKaratOrder = value; }
        private byte _syndicateKaratOrder;

        [JsonPropertyOrder(7)]
        [JsonPropertyName("syndicateKaratActive")]
        public bool SyndicateKaratActive { get => _syndicateKaratActive; set => _syndicateKaratActive = value; }
        private bool _syndicateKaratActive;

        [JsonPropertyOrder(7)]
        [JsonPropertyName("syndicateKaratCreatedAt")]
        public DateTime SyndicateKaratCreatedAt { get => _syndicateKaratCreatedAt; set => _syndicateKaratCreatedAt = value; }
        private DateTime _syndicateKaratCreatedAt;
    }
}
