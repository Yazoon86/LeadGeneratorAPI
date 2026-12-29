using GoldPrice.Models.Generic;
using System.Text.Json.Serialization;

namespace LeadGenerator.Models.Syndicate
{
    public class GetSyndicatePricesResponse
    {
        [JsonPropertyOrder(0)]
        [JsonPropertyName("response")]
        public GoldPriceResponse Response { get => _response; set => _response = value; }
        private GoldPriceResponse _response = new GoldPriceResponse() { };


        [JsonPropertyOrder(1)]
        [JsonPropertyName("syndicatePrices")]
        public List<SyndicatePriceBrief> SyndicatePrices { get => _syndicatePrices; set => _syndicatePrices = value; }
        private List<SyndicatePriceBrief> _syndicatePrices = new List<SyndicatePriceBrief>() { };
    }
}
