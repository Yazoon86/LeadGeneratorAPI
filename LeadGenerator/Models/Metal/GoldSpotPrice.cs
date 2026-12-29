using System.Text.Json.Serialization;

namespace GoldPrice.Models.Metal
{
    public class GoldSpotPrice
    {
        public decimal Price { get => _price; set => _price = value; }
        private decimal _price = 0.00M;

        public decimal DailyOpenPrice { get => _dailyOpenPrice; set => _dailyOpenPrice = value; }
        private decimal _dailyOpenPrice = 0.00M;

        public DateTime LastUpdated { get => _lastUpdated; set => _lastUpdated = value; }
        private DateTime _lastUpdated;
    }
}
