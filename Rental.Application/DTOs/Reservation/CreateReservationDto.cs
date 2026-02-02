using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Application.DTOs.Reservation
{
    public class CreateReservationDto
    {
        public int CarId { get; set; }
        public DateTime PickupDate { get; set; }
        public string PickupTime { get; set; } = string.Empty;
        public DateTime DropOffDate { get; set; }
        public string DropOffTime { get; set; } = string.Empty;
        public int PickupLocationId { get; set; }
        public int DropOffLocationId { get; set; }

        // Customer Information
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? PassportNumber { get; set; }
        public string? DrivingLicenseNumber { get; set; }

        // Additional Services
        public bool WithDriver { get; set; } = false;
        public bool WithWiFi { get; set; } = false;
        public bool WithChildSeat { get; set; } = false;
        public int? ChildSeatCount { get; set; }
        public bool DeliveryToAddress { get; set; } = false;
        public string? DeliveryAddress { get; set; }

        public string? SpecialRequests { get; set; }
    }
}
