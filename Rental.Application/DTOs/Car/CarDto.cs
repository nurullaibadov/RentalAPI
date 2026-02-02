using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Application.DTOs.Car
{
    public class CarDto
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string FullName => $"{Brand} {Model}";
        public int Year { get; set; }
        public string? Color { get; set; }
        public int Seats { get; set; }
        public int Doors { get; set; }
        public string Transmission { get; set; } = string.Empty;
        public string FuelType { get; set; } = string.Empty;
        public decimal DailyPrice { get; set; }
        public decimal? WeeklyPrice { get; set; }
        public decimal? MonthlyPrice { get; set; }
        public string? MainImage { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsAvailable { get; set; }
        public string Status { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public List<string>? Images { get; set; }
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
    }
}
