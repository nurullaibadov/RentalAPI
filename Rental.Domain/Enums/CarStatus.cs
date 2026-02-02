using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Domain.Enums
{
    public enum CarStatus
    {
        Available = 1,
        Reserved = 2,
        Rented = 3,
        Maintenance = 4,
        OutOfService = 5
    }
}
