using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Application.DTOs.Review
{
    public class CreateReviewDto
    {
        public string CustomerName { get; set; } = string.Empty;
        public string? CustomerTitle { get; set; }
        public string Comment { get; set; } = string.Empty;
        public int Rating { get; set; }
        public int? CarId { get; set; }
        public int? CustomerId { get; set; }
    }
}
