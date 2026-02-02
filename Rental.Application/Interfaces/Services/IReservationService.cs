using Rental.Application.DTOs.Common;
using Rental.Application.DTOs.Reservation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Application.Interfaces.Services
{
    public interface IReservationService
    {
        Task<ApiResponse<ReservationDto>> CreateReservationAsync(CreateReservationDto dto);
        Task<ApiResponse<ReservationDto>> GetReservationByIdAsync(int id);
        Task<ApiResponse<ReservationDto>> GetReservationByNumberAsync(string reservationNumber);
        Task<ApiResponse<PaginatedResult<ReservationDto>>> GetAllReservationsAsync(int pageNumber, int pageSize);
        Task<ApiResponse<List<ReservationDto>>> GetCustomerReservationsAsync(int customerId);
        Task<ApiResponse<ReservationDto>> UpdateReservationAsync(UpdateReservationDto dto);
        Task<ApiResponse<bool>> CancelReservationAsync(int id, string reason);
        Task<ApiResponse<decimal>> CalculatePriceAsync(int carId, DateTime pickupDate, DateTime dropOffDate);
    }
}
