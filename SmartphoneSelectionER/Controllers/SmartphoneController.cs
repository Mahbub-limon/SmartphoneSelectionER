using Microsoft.AspNetCore.Mvc;
using SmartphoneSelectionER.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartphoneSelectionER.Controllers
{
    public class SmartphoneController : Controller
    {
        // GET: Smartphone/Index (পেজ লোডের সময়)
        public ActionResult Index(
            double? priceWeight,
            double? cameraWeight,
            double? batteryWeight,
            double? performanceWeight)
        {
            double pWeight = priceWeight ?? 0.30;
            double cWeight = cameraWeight ?? 0.25;
            double bWeight = batteryWeight ?? 0.25;
            double pfWeight = performanceWeight ?? 0.20;

            List<Smartphone> smartphones = GetSampleSmartphones();
            foreach (var phone in smartphones)
            {
                phone.FinalERScore = CalculateERScore(phone, pWeight, cWeight, bWeight, pfWeight);
            }

            smartphones = smartphones.OrderByDescending(x => x.FinalERScore).ToList();
            for (int i = 0; i < smartphones.Count; i++) smartphones[i].Rank = i + 1;

            RankingViewModel viewModel = new RankingViewModel
            {
                Smartphones = smartphones,
                TopSmartphone = smartphones.FirstOrDefault()?.Name ?? "N/A",
                TopScore = smartphones.FirstOrDefault()?.FinalERScore ?? 0,
                PriceWeight = Math.Round(pWeight, 2),
                CameraWeight = Math.Round(cWeight, 2),
                BatteryWeight = Math.Round(bWeight, 2),
                PerformanceWeight = Math.Round(pfWeight, 2)
            };
            return View(viewModel);
        }

        // Ajax কলের জন্য – JSON রিটার্ন করে
        [HttpGet]
        public IActionResult GetRankingAjax(
            double priceWeight = 0.30,
            double cameraWeight = 0.25,
            double batteryWeight = 0.25,
            double performanceWeight = 0.20)
        {
            var smartphones = GetSampleSmartphones();
            foreach (var phone in smartphones)
            {
                phone.FinalERScore = Math.Round(
                    (phone.PriceScore * priceWeight) +
                    (phone.CameraScore * cameraWeight) +
                    (phone.BatteryScore * batteryWeight) +
                    (phone.PerformanceScore * performanceWeight), 4);
            }

            smartphones = smartphones.OrderByDescending(x => x.FinalERScore).ToList();
            for (int i = 0; i < smartphones.Count; i++) smartphones[i].Rank = i + 1;

            var viewModel = new RankingViewModel
            {
                Smartphones = smartphones,
                TopSmartphone = smartphones.FirstOrDefault()?.Name ?? "N/A",
                TopScore = smartphones.FirstOrDefault()?.FinalERScore ?? 0,
                PriceWeight = Math.Round(priceWeight, 2),
                CameraWeight = Math.Round(cameraWeight, 2),
                BatteryWeight = Math.Round(batteryWeight, 2),
                PerformanceWeight = Math.Round(performanceWeight, 2)
            };
            return Json(viewModel);
        }

        private double CalculateERScore(Smartphone phone, double pw, double cw, double bw, double perfw)
        {
            return Math.Round((phone.PriceScore * pw) + (phone.CameraScore * cw) + (phone.BatteryScore * bw) + (phone.PerformanceScore * perfw), 4);
        }

        private List<Smartphone> GetSampleSmartphones()
        {
            return new List<Smartphone>
            {
                new Smartphone { Id = 1, Name = "Samsung Galaxy A54", Brand = "Samsung", PriceScore = 0.70, CameraScore = 0.80, BatteryScore = 0.80, PerformanceScore = 0.70 },
                new Smartphone { Id = 2, Name = "iPhone 13", Brand = "Apple", PriceScore = 0.40, CameraScore = 0.90, BatteryScore = 0.70, PerformanceScore = 1.00 },
                new Smartphone { Id = 3, Name = "Xiaomi Redmi Note 12", Brand = "Xiaomi", PriceScore = 0.90, CameraScore = 0.70, BatteryScore = 0.90, PerformanceScore = 0.60 },
                new Smartphone { Id = 4, Name = "OnePlus Nord CE 3", Brand = "OnePlus", PriceScore = 0.60, CameraScore = 0.70, BatteryScore = 0.80, PerformanceScore = 0.80 }
            };
        }
    }
}