using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Application.DTOs.Location
{
    public class LocationDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Code { get; set; }
        public string? Phone { get; set; }
        public string? WorkingHours { get; set; }
        public bool IsAirport { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
    }
}
