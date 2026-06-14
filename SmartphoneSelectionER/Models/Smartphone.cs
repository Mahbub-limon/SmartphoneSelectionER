namespace SmartphoneSelectionER.Models
{
    /// <summary>
    /// Represents a smartphone with multiple criteria scores
    /// </summary>
    public class Smartphone
    {
        // Basic information
        public int Id { get; set; }
        public string Name { get; set; }
        public string Brand { get; set; }

        // Criteria Scores (0-1 scale)
        public double PriceScore { get; set; }      // Higher = Better value for money
        public double CameraScore { get; set; }     // Higher = Better camera
        public double BatteryScore { get; set; }    // Higher = Better battery life
        public double PerformanceScore { get; set; } // Higher = Better performance

        // Calculated by Evidential Reasoning
        public double FinalERScore { get; set; }
        public int Rank { get; set; }
    }
}