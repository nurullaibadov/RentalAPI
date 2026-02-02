using Rental.Domain.Common;
using Rental.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Domain.Entities
{
    public class Translation : BaseEntity
    {
        public string EntityType { get; set; } = string.Empty; // "Category", "Service", etc.
        public int EntityId { get; set; }
        public string FieldName { get; set; } = string.Empty; // "Name", "Description", etc.
        public Language Language { get; set; }
        public string Value { get; set; } = string.Empty;
    }
}
