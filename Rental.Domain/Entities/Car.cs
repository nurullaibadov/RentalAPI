using Rental.Domain.Common;
using Rental.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Domain.Entities
{
    public class Car : BaseEntity
    {
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string PlateNumber { get; set; } = string.Empty;
        public string? Color { get; set; }
        public int Seats { get; set; }
        public int Doors { get; set; }
        public TransmissionType Transmission { get; set; }
        public FuelType FuelType { get; set; }
        public decimal DailyPrice { get; set; }
        public decimal? WeeklyPrice { get; set; }
        public decimal? MonthlyPrice { get; set; }
        public decimal? DepositAmount { get; set; }
        public int Mileage { get; set; }
        public string? LicenseType { get; set; }
        public bool HasAirConditioning { get; set; } = true;
        public bool HasGPS { get; set; } = false;
        public bool HasBluetooth { get; set; } = false;
        public bool HasUSB { get; set; } = false;
        public bool HasBackCamera { get; set; } = false;
        public bool HasParkingSensor { get; set; } = false;
        public bool IsFeatured { get; set; } = false;
        public bool IsAvailable { get; set; } = true;
        public CarStatus Status { get; set; } = CarStatus.Available;
        public string? MainImage { get; set; }
        public string? Description { get; set; }
        public int CategoryId { get; set; }

        // Navigation Properties
        public virtual Category Category { get; set; } = null!;
        public virtual ICollection<CarImage> Images { get; set; } = new List<CarImage>();
        public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
