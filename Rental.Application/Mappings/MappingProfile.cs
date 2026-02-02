using AutoMapper;
using Rental.Application.DTOs.Auth;
using Rental.Application.DTOs.Blog;
using Rental.Application.DTOs.Car;
using Rental.Application.DTOs.Category;
using Rental.Application.DTOs.Customer;
using Rental.Application.DTOs.Location;
using Rental.Application.DTOs.Reservation;
using Rental.Application.DTOs.Review;
using Rental.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Car Mappings
            CreateMap<Car, CarDto>()
                .ForMember(dest => dest.Transmission, opt => opt.MapFrom(src => src.Transmission.ToString()))
                .ForMember(dest => dest.FuelType, opt => opt.MapFrom(src => src.FuelType.ToString()))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images.Select(i => i.ImageUrl).ToList()))
                .ForMember(dest => dest.ReviewCount, opt => opt.MapFrom(src => src.Reviews.Count))
                .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src =>
                    src.Reviews.Any() ? src.Reviews.Average(r => r.Rating) : 0));

            CreateMap<Car, CarDetailDto>()
                .IncludeBase<Car, CarDto>()
                .ForMember(dest => dest.Reviews, opt => opt.MapFrom(src => src.Reviews));

            CreateMap<CreateCarDto, Car>();
            CreateMap<UpdateCarDto, Car>();

            // Category Mappings
            CreateMap<Category, CategoryDto>()
                .ForMember(dest => dest.CarCount, opt => opt.MapFrom(src => src.Cars.Count));
            CreateMap<CreateCategoryDto, Category>()
                .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => GenerateSlug(src.Name)));

            // Location Mappings
            CreateMap<Location, LocationDto>();

            // Customer Mappings
            CreateMap<Customer, CustomerDto>()
                .ForMember(dest => dest.TotalReservations, opt => opt.MapFrom(src => src.Reservations.Count));

            // Reservation Mappings
            CreateMap<Reservation, ReservationDto>()
                .ForMember(dest => dest.PickupTime, opt => opt.MapFrom(src => src.PickupTime.ToString("HH:mm")))
                .ForMember(dest => dest.DropOffTime, opt => opt.MapFrom(src => src.DropOffTime.ToString("HH:mm")))
                .ForMember(dest => dest.PaymentStatus, opt => opt.MapFrom(src => src.PaymentStatus.ToString()))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.CarBrand, opt => opt.MapFrom(src => src.Car.Brand))
                .ForMember(dest => dest.CarModel, opt => opt.MapFrom(src => src.Car.Model))
                .ForMember(dest => dest.CarImage, opt => opt.MapFrom(src => src.Car.MainImage ?? ""))
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => $"{src.Customer.FirstName} {src.Customer.LastName}"))
                .ForMember(dest => dest.CustomerEmail, opt => opt.MapFrom(src => src.Customer.Email))
                .ForMember(dest => dest.CustomerPhone, opt => opt.MapFrom(src => src.Customer.Phone))
                .ForMember(dest => dest.PickupLocationName, opt => opt.MapFrom(src => src.PickupLocation.Name))
                .ForMember(dest => dest.DropOffLocationName, opt => opt.MapFrom(src => src.DropOffLocation.Name));

            // Review Mappings
            CreateMap<Review, ReviewDto>()
                .ForMember(dest => dest.CarName, opt => opt.MapFrom(src =>
                    src.Car != null ? $"{src.Car.Brand} {src.Car.Model}" : null));
            CreateMap<CreateReviewDto, Review>();

            // Blog Mappings
            CreateMap<BlogPost, BlogPostDto>();
            CreateMap<BlogPost, BlogPostDetailDto>();

            // Auth Mappings
            CreateMap<User, UserInfoDto>()
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.Name));
        }

        private static string GenerateSlug(string name)
        {
            return name.ToLower()
                .Replace(" ", "-")
                .Replace("ə", "e")
                .Replace("ı", "i")
                .Replace("ö", "o")
                .Replace("ü", "u")
                .Replace("ç", "c")
                .Replace("ş", "s")
                .Replace("ğ", "g");
        }
    }
}
