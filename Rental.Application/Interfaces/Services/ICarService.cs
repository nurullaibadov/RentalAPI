using Rental.Application.DTOs.Car;
using Rental.Application.DTOs.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Application.Interfaces.Services
{
    public interface ICarService
    {
        Task<ApiResponse<PaginatedResult<CarDto>>> GetAllCarsAsync(int pageNumber, int pageSize);
        Task<ApiResponse<CarDetailDto>> GetCarByIdAsync(int id);
        Task<ApiResponse<PaginatedResult<CarDto>>> SearchCarsAsync(CarSearchDto searchDto);
        Task<ApiResponse<List<CarDto>>> GetFeaturedCarsAsync();
        Task<ApiResponse<List<CarDto>>> GetCarsByCategoryAsync(int categoryId);
        Task<ApiResponse<CarDto>> CreateCarAsync(CreateCarDto dto);
        Task<ApiResponse<CarDto>> UpdateCarAsync(UpdateCarDto dto);
        Task<ApiResponse<bool>> DeleteCarAsync(int id);
        Task<ApiResponse<bool>> CheckAvailabilityAsync(int carId, DateTime pickupDate, DateTime dropOffDate);
    }
}
