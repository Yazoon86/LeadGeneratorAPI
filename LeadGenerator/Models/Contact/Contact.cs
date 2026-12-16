using System.Text.Json.Serialization;

namespace LeadGenerator.Models.Contact
{
    public class Contact
    {
        [JsonPropertyOrder(0)]
        [JsonPropertyName("ContactStore")]
        public string ContactStore { get => contactStore; set => contactStore = value; }
        private string contactStore = "";

        [JsonPropertyOrder(1)]
        [JsonPropertyName("ContactFullName")]
        public string ContactFullName { get => contactFullName; set => contactFullName = value; }
        private string contactFullName = "";

        [JsonPropertyOrder(2)]
        [JsonPropertyName("ContactTelNo")]
        public string ContactTelNo { get => contactTelNo; set => contactTelNo = value; }
        private string contactTelNo = "";
    }
}
