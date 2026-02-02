using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Application.DTOs.Review
{
    public class ReviewDto
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string? CustomerTitle { get; set; }
        public string? CustomerImage { get; set; }
        public string Comment { get; set; } = string.Empty;
        public int Rating { get; set; }
        public bool IsFeatured { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CarName { get; set; }
    }
}
