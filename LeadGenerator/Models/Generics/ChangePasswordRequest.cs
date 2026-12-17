using System.Text.Json.Serialization;

namespace LeadGenerator.Models.Generics
{
    public class ChangePasswordRequest
    {
        [JsonPropertyOrder(0)]
        [JsonPropertyName("storeAlias")]
        public string StoreAlias { get => _storeAlias; set => _storeAlias = value; }
        private string _storeAlias = "";

        [JsonPropertyOrder(1)]
        [JsonPropertyName("currentPassword")]
        public string CurrentPassword { get => _currentPassword; set => _currentPassword = value; }
        private string _currentPassword = "";

        [JsonPropertyOrder(2)]
        [JsonPropertyName("newPassword")]
        public string NewPassword { get => _newPassword; set => _newPassword = value; }
        private string _newPassword = "";

        [JsonPropertyOrder(3)]
        [JsonPropertyName("confirmPassword")]
        public string ConfirmPassword { get => _confirmPassword; set => _confirmPassword = value; }
        private string _confirmPassword = "";
    }
}
