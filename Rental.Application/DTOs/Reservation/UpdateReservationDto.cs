using Rental.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Application.DTOs.Reservation
{
    public class UpdateReservationDto
    {
        public int Id { get; set; }
        public ReservationStatus Status { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public decimal? PaidAmount { get; set; }
        public string? Notes { get; set; }
        public DateTime? ActualPickupDate { get; set; }
        public DateTime? ActualDropOffDate { get; set; }
        public int? ActualMileage { get; set; }
    }
}
