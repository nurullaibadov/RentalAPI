using Rental.Application.DTOs.Auth;
using Rental.Application.DTOs.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<ApiResponse<TokenDto>> LoginAsync(LoginDto dto);
        Task<ApiResponse<TokenDto>> RegisterAsync(RegisterDto dto);
        Task<ApiResponse<TokenDto>> RefreshTokenAsync(string refreshToken);
        Task<ApiResponse<bool>> LogoutAsync(int userId);
        Task<ApiResponse<bool>> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
    }
}
