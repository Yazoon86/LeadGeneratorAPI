using MetalAPI.Models.Generics;
using System.Text.Json.Serialization;

namespace LeadGenerator.Models.Contact
{
    public class GetContactsByBusinessResponse
    {
        [JsonPropertyOrder(0)]
        [JsonPropertyName("response")]
        public XauSResponse Response { get => _response; set => _response = value; }
        private XauSResponse _response = new XauSResponse() { };

        [JsonPropertyOrder(1)]
        [JsonPropertyName("contacts")]
        public List<Contact> Contacts { get => _contacts; set => _contacts = value; }
        private List<Contact> _contacts = new List<Contact>() { };
    }
}
