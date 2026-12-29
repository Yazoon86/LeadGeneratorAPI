using System.Net.NetworkInformation;
using System.Text.Json.Serialization;

namespace GoldPrice.Models.Generic
{
    public class GoldPriceResponse
    {
        [JsonPropertyOrder(0)]
        [JsonPropertyName("Status")]
        public bool Status { get => _status; set => _status = value; }
        private bool _status;

        [JsonPropertyOrder(1)]
        [JsonPropertyName("message")]
        public string Message { get => _message; set => _message = value; }
        private string _message = "";
    }
}
