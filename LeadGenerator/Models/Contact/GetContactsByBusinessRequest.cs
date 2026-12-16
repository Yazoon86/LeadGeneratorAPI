using System.Text.Json.Serialization;

namespace LeadGenerator.Models.Contact
{
    public class GetContactsByBusinessRequest
    {
        [JsonPropertyOrder(0)]
        [JsonPropertyName("storeAlias")]
        public string StoreAlias { get => _storeAlias; set => _storeAlias = value; }
        private string _storeAlias = "";
    }
}
