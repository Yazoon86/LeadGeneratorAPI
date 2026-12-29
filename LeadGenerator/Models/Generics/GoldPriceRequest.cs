using System.Text.Json.Serialization;

namespace GoldPrice.Models.Generic
{
    public class GoldPriceRequest
    {
        [JsonPropertyOrder(0)]
        [JsonPropertyName("userName")]
        public string UserName { get => _userName; set => _userName = value; }
        private string _userName = "";

        [JsonPropertyOrder(1)]
        [JsonPropertyName("password")]
        public string Password { get => _password; set => _password = value; }
        private string _password = "";

        [JsonPropertyOrder(2)]
        [JsonPropertyName("languageCode")]
        public string LanguageCode { get => _languageCode; set => _languageCode = value; }
        private string _languageCode = "";

    }
}
