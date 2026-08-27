using Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(RegisterRequest request);

        Task<TokenResponse?> LoginAsync(LoginRequest request);

        Task<TokenResponse?> RefreshTokenAsync(
            RefreshTokenRequest request);
    }
}
