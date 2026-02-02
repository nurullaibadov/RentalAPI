using Rental.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Domain.Entities
{
    public class Review : BaseEntity
    {
        public string CustomerName { get; set; } = string.Empty;
        public string? CustomerTitle { get; set; }
        public string? CustomerImage { get; set; }
        public string Comment { get; set; } = string.Empty;
        public int Rating { get; set; } // 1-5
        public bool IsApproved { get; set; } = false;
        public bool IsFeatured { get; set; } = false;
        public DateTime? ApprovedAt { get; set; }
        public int? CarId { get; set; }
        public int? CustomerId { get; set; }

        // Navigation Properties
        public virtual Car? Car { get; set; }
        public virtual Customer? Customer { get; set; }
    }
}
