using FluentValidation;
using Rental.Application.DTOs.Car;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Application.Validators.Car
{
    public class CreateCarDtoValidator : AbstractValidator<CreateCarDto>
    {
        public CreateCarDtoValidator()
        {
            RuleFor(x => x.Brand)
                .NotEmpty().WithMessage("Marka adı gereklidir")
                .MaximumLength(100).WithMessage("Marka adı 100 karakterden uzun olamaz");

            RuleFor(x => x.Model)
                .NotEmpty().WithMessage("Model adı gereklidir")
                .MaximumLength(100).WithMessage("Model adı 100 karakterden uzun olamaz");

            RuleFor(x => x.Year)
                .InclusiveBetween(2000, DateTime.Now.Year + 1)
                .WithMessage($"Yıl 2000 ile {DateTime.Now.Year + 1} arasında olmalıdır");

            RuleFor(x => x.PlateNumber)
                .NotEmpty().WithMessage("Plaka numarası gereklidir")
                .MaximumLength(20).WithMessage("Plaka numarası 20 karakterden uzun olamaz");

            RuleFor(x => x.Seats)
                .InclusiveBetween(2, 9).WithMessage("Koltuk sayısı 2-9 arasında olmalıdır");

            RuleFor(x => x.Doors)
                .InclusiveBetween(2, 5).WithMessage("Kapı sayısı 2-5 arasında olmalıdır");

            RuleFor(x => x.DailyPrice)
                .GreaterThan(0).WithMessage("Günlük fiyat 0'dan büyük olmalıdır");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("Kategori seçilmelidir");

            RuleFor(x => x.Mileage)
                .GreaterThanOrEqualTo(0).WithMessage("Kilometre 0'dan küçük olamaz");
        }
    }
}
