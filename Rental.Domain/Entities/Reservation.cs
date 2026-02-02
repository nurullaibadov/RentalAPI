using Rental.Domain.Common;
using Rental.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Domain.Entities
{
    public class Reservation : BaseEntity
    {
        public string ReservationNumber { get; set; } = string.Empty;
        public DateTime PickupDate { get; set; }
        public DateTime PickupTime { get; set; }
        public DateTime DropOffDate { get; set; }
        public DateTime DropOffTime { get; set; }
        public int TotalDays { get; set; }
        public decimal DailyRate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? ExtraCharges { get; set; }
        public decimal FinalAmount { get; set; }
        public decimal? PaidAmount { get; set; }
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
        public string? SpecialRequests { get; set; }
        public string? Notes { get; set; }
        public bool WithDriver { get; set; } = false;
        public bool WithWiFi { get; set; } = false;
        public bool WithChildSeat { get; set; } = false;
        public int? ChildSeatCount { get; set; }
        public bool DeliveryToAddress { get; set; } = false;
        public string? DeliveryAddress { get; set; }
        public DateTime? ActualPickupDate { get; set; }
        public DateTime? ActualDropOffDate { get; set; }
        public int? ActualMileage { get; set; }
        public string? CancellationReason { get; set; }
        public DateTime? CancelledAt { get; set; }

        // Foreign Keys
        public int CarId { get; set; }
        public int CustomerId { get; set; }
        public int PickupLocationId { get; set; }
        public int DropOffLocationId { get; set; }

        // Navigation Properties
        public virtual Car Car { get; set; } = null!;
        public virtual Customer Customer { get; set; } = null!;
        public virtual Location PickupLocation { get; set; } = null!;
        public virtual Location DropOffLocation { get; set; } = null!;
    }
}
