using System.Text.Json.Serialization;

namespace GoldPrice.Models.Metal
{
    public class GoldKarat
    {
        public long GKtId { get => _gktId; set => _gktId = value; }
        private long _gktId;

        public string GKtName { get => _gktName; set => _gktName = value; }
        private string _gktName = "";

        public decimal GKtPurity { get => _gktPurity; set => _gktPurity = value; }
        private decimal _gktPurity;

        public string GKtRemarks { get => _gktRemarks; set => _gktRemarks = value; }
        private string _gktRemarks = "";

        public bool GKtActive { get => _gktActive; set => _gktActive = value; }
        private bool _gktActive;
    }
}
