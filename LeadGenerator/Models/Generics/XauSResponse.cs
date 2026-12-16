using System.Text.Json.Serialization;

namespace MetalAPI.Models.Generics
{
    public class XauSResponse
    {
        [JsonPropertyOrder(0)]
        [JsonPropertyName("status")]
        public bool Status { get => _status; set => _status = value; }
        private bool _status = false;

        [JsonPropertyOrder(1)]
        [JsonPropertyName("message")]
        public string Message { get => _message; set => _message = value; }
        private string _message = "";
    }
}
