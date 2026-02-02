using Rental.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Rental.Domain.Entities
{
    public class Location : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Code { get; set; } // [GYD], [GBB] gibi
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string? Phone { get; set; }
        public string? WorkingHours { get; set; }
        public bool IsAirport { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; }

        // Navigation Properties
        public virtual ICollection<Reservation> PickupReservations { get; set; } = new List<Reservation>();
        public virtual ICollection<Reservation> DropOffReservations { get; set; } = new List<Reservation>();
        public virtual ICollection<Translation> Translations { get; set; } = new List<Translation>();
    }
}
