using System;
using System.Collections.Generic;

namespace SmartphoneSelectionER.Models
{
    /// <summary>
    /// ViewModel to pass data from Controller to View
    /// Includes both smartphones and weight information
    /// </summary>
    public class RankingViewModel
    {
        public List<Smartphone> Smartphones { get; set; }
        public string TopSmartphone { get; set; }
        public double TopScore { get; set; }

        // Weights for Evidential Reasoning
        public double PriceWeight { get; set; }
        public double CameraWeight { get; set; }
        public double BatteryWeight { get; set; }
        public double PerformanceWeight { get; set; }

        // Method to calculate total weights (for validation)
        public double GetTotalWeight()
        {
            return PriceWeight + CameraWeight + BatteryWeight + PerformanceWeight;
        }

        public RankingViewModel()
        {
            Smartphones = new List<Smartphone>();
        }
    }
}