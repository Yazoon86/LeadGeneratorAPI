using MetalAPI.Models.Generics;
using System.Text.Json.Serialization;

namespace LeadGenerator.Models.Generics
{
    public class LoginResponse
    {
        [JsonPropertyOrder(0)]
        [JsonPropertyName("response")]
        public XauSResponse Response { get => _response; set => _response = value; }
        private XauSResponse _response = new XauSResponse() { };

        [JsonPropertyOrder(1)]
        [JsonPropertyName("storeAlias")]
        public string StoreAlias { get => _storeAlias; set => _storeAlias = value; }
        private string _storeAlias = "";

        [JsonPropertyOrder(2)]
        [JsonPropertyName("storeRegisteredName")]
        public string StoreRegisteredName { get => _storeRegisteredName; set => _storeRegisteredName = value; }
        private string _storeRegisteredName = "";
    }
}
