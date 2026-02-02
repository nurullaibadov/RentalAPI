using FluentValidation;
using Rental.Application.DTOs.Reservation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Application.Validators.Reservation
{
    public class CreateReservationDtoValidator : AbstractValidator<CreateReservationDto>
    {
        public CreateReservationDtoValidator()
        {
            RuleFor(x => x.CarId)
                .GreaterThan(0).WithMessage("Araç seçilmelidir");

            RuleFor(x => x.PickupDate)
                .GreaterThanOrEqualTo(DateTime.Today)
                .WithMessage("Başlangıç tarihi bugünden önce olamaz");

            RuleFor(x => x.DropOffDate)
                .GreaterThan(x => x.PickupDate)
                .WithMessage("Bitiş tarihi başlangıç tarihinden sonra olmalıdır");

            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("Ad gereklidir")
                .MaximumLength(50).WithMessage("Ad 50 karakterden uzun olamaz");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Soyad gereklidir")
                .MaximumLength(50).WithMessage("Soyad 50 karakterden uzun olamaz");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email gereklidir")
                .EmailAddress().WithMessage("Geçerli bir email adresi giriniz");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Telefon numarası gereklidir")
                .Matches(@"^(\+994|0)?[0-9]{9}$")
                .WithMessage("Geçerli bir telefon numarası giriniz");

            RuleFor(x => x.PickupLocationId)
                .GreaterThan(0).WithMessage("Alış lokasyonu seçilmelidir");

            RuleFor(x => x.DropOffLocationId)
                .GreaterThan(0).WithMessage("Teslim lokasyonu seçilmelidir");

            When(x => x.WithChildSeat, () =>
            {
                RuleFor(x => x.ChildSeatCount)
                    .GreaterThan(0).WithMessage("Çocuk koltuğu sayısı belirtilmelidir")
                    .LessThanOrEqualTo(3).WithMessage("Maksimum 3 çocuk koltuğu eklenebilir");
            });

            When(x => x.DeliveryToAddress, () =>
            {
                RuleFor(x => x.DeliveryAddress)
                    .NotEmpty().WithMessage("Teslimat adresi belirtilmelidir");
            });
        }
    }
}
