using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Application.DTOs.Reservation
{
    public class ReservationDto
    {
        public int Id { get; set; }
        public string ReservationNumber { get; set; } = string.Empty;
        public DateTime PickupDate { get; set; }
        public string PickupTime { get; set; } = string.Empty;
        public DateTime DropOffDate { get; set; }
        public string DropOffTime { get; set; } = string.Empty;
        public int TotalDays { get; set; }
        public decimal DailyRate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal FinalAmount { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool WithDriver { get; set; }
        public bool WithWiFi { get; set; }
        public bool WithChildSeat { get; set; }
        public int? ChildSeatCount { get; set; }
        public bool DeliveryToAddress { get; set; }
        public string? DeliveryAddress { get; set; }

        // Related entities
        public string CarBrand { get; set; } = string.Empty;
        public string CarModel { get; set; } = string.Empty;
        public string CarImage { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string PickupLocationName { get; set; } = string.Empty;
        public string DropOffLocationName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
