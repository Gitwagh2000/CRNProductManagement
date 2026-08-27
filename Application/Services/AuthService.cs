using Application.DTOs.Auth;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IUnitOfWork _unitOfWork;

        public AuthService(
            IUserRepository userRepository,
            IRefreshTokenRepository refreshTokenRepository,
            IJwtTokenService jwtTokenService,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _jwtTokenService = jwtTokenService;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> RegisterAsync(RegisterRequest request)
        {
            var emailExists =
                await _userRepository.EmailExistsAsync(request.Email);

            if (emailExists)
            {
                return false;
            }

            if (!Enum.IsDefined(typeof(UserRole), request.Role))
            {
                return false;
            }

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(
                    request.Password),
                Role = (UserRole)request.Role,
                CreatedBy = request.Username,
                IsActive = true,
                IsDeleted = false
            };

            await _userRepository.AddAsync(user);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<TokenResponse?> LoginAsync(
            LoginRequest request)
        {
            var user =
                await _userRepository.GetByEmailAsync(request.Email);

            if (user == null)
            {
                return null;
            }

            var passwordValid =
                BCrypt.Net.BCrypt.Verify(
                    request.Password,
                    user.PasswordHash);

            if (!passwordValid)
            {
                return null;
            }

            var accessToken =
                _jwtTokenService.GenerateAccessToken(user);

            var refreshToken = GenerateRefreshToken(user.Id);

            await _refreshTokenRepository.AddAsync(refreshToken);

            await _unitOfWork.SaveChangesAsync();

            return new TokenResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
                AccessTokenExpiresOn =
                    DateTime.UtcNow.AddMinutes(15),
                RefreshTokenExpiresOn =
                    refreshToken.ExpiresOn
            };
        }

        public async Task<TokenResponse?> RefreshTokenAsync(
            RefreshTokenRequest request)
        {
            var refreshToken =
                await _refreshTokenRepository
                    .GetByTokenAsync(request.RefreshToken);

            if (refreshToken == null)
            {
                return null;
            }

            if (refreshToken.IsRevoked ||
                refreshToken.ExpiresOn <= DateTime.UtcNow)
            {
                return null;
            }

            var user = refreshToken.User;

            // Revoke old refresh token
            refreshToken.IsRevoked = true;

            await _refreshTokenRepository.UpdateAsync(refreshToken);

            // Generate new tokens
            var accessToken =
                _jwtTokenService.GenerateAccessToken(user);

            var newRefreshToken = GenerateRefreshToken(user.Id);

            await _refreshTokenRepository.AddAsync(
                newRefreshToken);

            await _unitOfWork.SaveChangesAsync();

            return new TokenResponse
            {
                AccessToken = accessToken,
                RefreshToken = newRefreshToken.Token,
                AccessTokenExpiresOn =
                    DateTime.UtcNow.AddMinutes(15),
                RefreshTokenExpiresOn =
                    newRefreshToken.ExpiresOn
            };
        }

        private static RefreshToken GenerateRefreshToken(int userId)
        {
            return new RefreshToken
            {
                Token = Guid.NewGuid().ToString("N"),
                UserId = userId,
                ExpiresOn = DateTime.UtcNow.AddDays(30),
                CreatedOn = DateTime.UtcNow,
                IsRevoked = false
            };
        }
    }
}
