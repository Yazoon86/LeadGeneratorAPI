using System.Text.Json.Serialization;

namespace LeadGenerator.Models.Generics
{
    public class LoginRequest
    {
        [JsonPropertyOrder(0)]
        [JsonPropertyName("storeEmail")]
        public string StoreEmail { get => storeEmail; set => storeEmail = value; }
        private string storeEmail = "";

        [JsonPropertyOrder(1)]
        [JsonPropertyName("storePassword")]
        public string StorePassword { get => storePassword; set => storePassword = value; }
        private string storePassword = "";
    }
}
