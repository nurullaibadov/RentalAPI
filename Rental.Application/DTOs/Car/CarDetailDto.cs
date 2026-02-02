using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Application.DTOs.Car
{
    public class CarDetailDto : CarDto
    {
        public string PlateNumber { get; set; } = string.Empty;
        public int Mileage { get; set; }
        public decimal? DepositAmount { get; set; }
        public string? LicenseType { get; set; }
        public bool HasAirConditioning { get; set; }
        public bool HasGPS { get; set; }
        public bool HasBluetooth { get; set; }
        public bool HasUSB { get; set; }
        public bool HasBackCamera { get; set; }
        public bool HasParkingSensor { get; set; }
        public string? Description { get; set; }
        public List<ReviewDto>? Reviews { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
