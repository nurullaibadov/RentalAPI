using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Application.DTOs.Car
{
    public class UpdateCarDto : CreateCarDto
    {
        public int Id { get; set; }
    }
}
