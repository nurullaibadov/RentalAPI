using FluentValidation;
using Rental.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Application.Validators.Auth
{
    public class RegisterDtoValidator : AbstractValidator<RegisterDto>
    {
        public RegisterDtoValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Kullanıcı adı gereklidir")
                .MinimumLength(3).WithMessage("Kullanıcı adı en az 3 karakter olmalıdır")
                .MaximumLength(50).WithMessage("Kullanıcı adı 50 karakterden uzun olamaz");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email gereklidir")
                .EmailAddress().WithMessage("Geçerli bir email adresi giriniz");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Şifre gereklidir")
                .MinimumLength(6).WithMessage("Şifre en az 6 karakter olmalıdır")
                .Matches(@"[A-Z]").WithMessage("Şifre en az bir büyük harf içermelidir")
                .Matches(@"[a-z]").WithMessage("Şifre en az bir küçük harf içermelidir")
                .Matches(@"[0-9]").WithMessage("Şifre en az bir rakam içermelidir");

            RuleFor(x => x.ConfirmPassword)
                .Equal(x => x.Password).WithMessage("Şifreler eşleşmiyor");

            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("Ad gereklidir");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Soyad gereklidir");
        }
    }
}
