using Microsoft.AspNetCore.Mvc;
using SmartphoneSelectionER.Models;
using System;
using System.Collections.Generic;
using System.Linq;


namespace SmartphoneSelectionER.Controllers
{
    /// <summary>
    /// Controller for smartphone ranking using Evidential Reasoning
    /// </summary>
    public class SmartphoneController : Controller
    {
        // GET: Smartphone/Index
        public ActionResult Index(double? priceWeight, double? cameraWeight,
                                   double? batteryWeight, double? performanceWeight)
        {
            // Default weights if not provided (must sum to 1.0)
            double pWeight = priceWeight ?? 0.30;
            double cWeight = cameraWeight ?? 0.25;
            double bWeight = batteryWeight ?? 0.25;
            double pfWeight = performanceWeight ?? 0.20;

            // Normalize weights to ensure they sum to 1.0
            double totalWeight = pWeight + cWeight + bWeight + pfWeight;
            if (totalWeight != 0)
            {
                pWeight /= totalWeight;
                cWeight /= totalWeight;
                bWeight /= totalWeight;
                pfWeight /= totalWeight;
            }

            // Step 1: Create dummy smartphone data
            List<Smartphone> smartphones = GetSampleSmartphones();

            // Step 2: Calculate Evidential Reasoning Score for each smartphone
            foreach (var phone in smartphones)
            {
                phone.FinalERScore = CalculateERScore(phone, pWeight, cWeight, bWeight, pfWeight);
            }

            // Step 3: Sort smartphones by ER score (descending)
            smartphones = smartphones.OrderByDescending(x => x.FinalERScore).ToList();

            // Step 4: Assign ranks
            for (int i = 0; i < smartphones.Count; i++)
            {
                smartphones[i].Rank = i + 1;
            }

            // Step 5: Create ViewModel with results
            RankingViewModel viewModel = new RankingViewModel
            {
                Smartphones = smartphones,
                TopSmartphone = smartphones.FirstOrDefault()?.Name ?? "N/A",
                TopScore = smartphones.FirstOrDefault()?.FinalERScore ?? 0,
                PriceWeight = Math.Round(pWeight, 4),
                CameraWeight = Math.Round(cWeight, 4),
                BatteryWeight = Math.Round(bWeight, 4),
                PerformanceWeight = Math.Round(pfWeight, 4)
            };

            return View(viewModel);
        }

        /// <summary>
        /// Calculates Evidential Reasoning Score using Weighted Sum Method
        /// ER Score = (Price × w1) + (Camera × w2) + (Battery × w3) + (Performance × w4)
        /// where w1 + w2 + w3 + w4 = 1.0
        /// </summary>
        private double CalculateERScore(Smartphone phone, double priceWeight,
                                        double cameraWeight, double batteryWeight,
                                        double performanceWeight)
        {
            double erScore = (phone.PriceScore * priceWeight) +
                            (phone.CameraScore * cameraWeight) +
                            (phone.BatteryScore * batteryWeight) +
                            (phone.PerformanceScore * performanceWeight);

            // Round to 4 decimal places for readability
            return Math.Round(erScore, 4);
        }

        /// <summary>
        /// Generates sample smartphone data for demonstration
        /// Scores are on a 0-1 scale (normalized)
        /// </summary>
        private List<Smartphone> GetSampleSmartphones()
        {
            return new List<Smartphone>
            {
                new Smartphone
                {
                    Id = 1,
                    Name = "iPhone 15 Pro",
                    Brand = "Apple",
                    PriceScore = 0.70,        // Good price value
                    CameraScore = 0.95,       // Excellent camera
                    BatteryScore = 0.85,      // Good battery
                    PerformanceScore = 0.98   // Best performance
                },
                new Smartphone
                {
                    Id = 2,
                    Name = "Samsung Galaxy S24",
                    Brand = "Samsung",
                    PriceScore = 0.65,        // Moderate price
                    CameraScore = 0.92,       // Excellent camera
                    BatteryScore = 0.88,      // Very good battery
                    PerformanceScore = 0.95   // Excellent performance
                },
                new Smartphone
                {
                    Id = 3,
                    Name = "Google Pixel 8",
                    Brand = "Google",
                    PriceScore = 0.75,        // Good price value
                    CameraScore = 0.98,       // Exceptional camera
                    BatteryScore = 0.80,      // Good battery
                    PerformanceScore = 0.90   // Very good performance
                },
                new Smartphone
                {
                    Id = 4,
                    Name = "OnePlus 12",
                    Brand = "OnePlus",
                    PriceScore = 0.85,        // Best price value
                    CameraScore = 0.85,       // Good camera
                    BatteryScore = 0.90,      // Excellent battery
                    PerformanceScore = 0.88   // Good performance
                },
                new Smartphone
                {
                    Id = 5,
                    Name = "Xiaomi 14 Ultra",
                    Brand = "Xiaomi",
                    PriceScore = 0.88,        // Excellent price value
                    CameraScore = 0.90,       // Very good camera
                    BatteryScore = 0.92,      // Excellent battery
                    PerformanceScore = 0.85   // Good performance
                }
            };
        }
    }
}