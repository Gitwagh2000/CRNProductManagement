using Application.DTOs.Auth;
using Application.Interfaces;
using CRN.ProductAPI.API.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API.Tests
{
    public class AuthControllerTest
    {
        private readonly Mock<IAuthService> _mockAuthService;
        private readonly AuthController _controller;

        public AuthControllerTest()
        {
            _mockAuthService = new Mock<IAuthService>();

            _controller = new AuthController(
                _mockAuthService.Object);

            // Create HttpContext
            var httpContext = new DefaultHttpContext();

            httpContext.TraceIdentifier = "test-trace-id";

            _controller.ControllerContext =
                new ControllerContext
                {
                    HttpContext = httpContext
                };
        }

        // =========================================================
        // REGISTER - SUCCESS
        // =========================================================

        [Fact]
        public async Task Register_ShouldReturn200_WhenRegistrationIsSuccessful()
        {
            // Arrange

            var request = new RegisterRequest
            {
                Username = "testuser",
                Email = "test@gmail.com",
                Password = "Password@123",
                Role = 1
            };

            _mockAuthService
                .Setup(x => x.RegisterAsync(request))
                .ReturnsAsync(true);

            // Act

            var result =
                await _controller.Register(request);

            // Assert

            var okResult =
                Assert.IsType<OkObjectResult>(result);

            Assert.Equal(
                StatusCodes.Status200OK,
                okResult.StatusCode);

            _mockAuthService.Verify(
                x => x.RegisterAsync(request),
                Times.Once);
        }

        // =========================================================
        // REGISTER - FAILURE
        // =========================================================

        [Fact]
        public async Task Register_ShouldReturn400_WhenRegistrationFails()
        {
            // Arrange

            var request = new RegisterRequest
            {
                Username = "testuser",
                Email = "existing@gmail.com",
                Password = "Password@123",
                Role = 1
            };

            _mockAuthService
                .Setup(x => x.RegisterAsync(request))
                .ReturnsAsync(false);

            // Act

            var result =
                await _controller.Register(request);

            // Assert

            var badRequest =
                Assert.IsType<BadRequestObjectResult>(result);

            Assert.Equal(
                StatusCodes.Status400BadRequest,
                badRequest.StatusCode);

            _mockAuthService.Verify(
                x => x.RegisterAsync(request),
                Times.Once);
        }

        // =========================================================
        // LOGIN - SUCCESS
        // =========================================================

        [Fact]
        public async Task Login_ShouldReturn200_WhenCredentialsAreValid()
        {
            // Arrange

            var request = new LoginRequest
            {
                Email = "test@gmail.com",
                Password = "Password@123"
            };

            var tokenResponse = new TokenResponse
            {
                AccessToken = "access-token",
                RefreshToken = "refresh-token",
                AccessTokenExpiresOn =
                    DateTime.UtcNow.AddMinutes(15),
                RefreshTokenExpiresOn =
                    DateTime.UtcNow.AddDays(30)
            };

            _mockAuthService
                .Setup(x => x.LoginAsync(request))
                .ReturnsAsync(tokenResponse);

            // Act

            var result =
                await _controller.Login(request);

            // Assert

            var okResult =
                Assert.IsType<OkObjectResult>(result);

            Assert.Equal(
                StatusCodes.Status200OK,
                okResult.StatusCode);

            Assert.Equal(
                tokenResponse,
                okResult.Value);

            _mockAuthService.Verify(
                x => x.LoginAsync(request),
                Times.Once);
        }

        // =========================================================
        // LOGIN - INVALID CREDENTIALS
        // =========================================================

        [Fact]
        public async Task Login_ShouldReturn401_WhenCredentialsAreInvalid()
        {
            // Arrange

            var request = new LoginRequest
            {
                Email = "wrong@gmail.com",
                Password = "WrongPassword"
            };

            _mockAuthService
                .Setup(x => x.LoginAsync(request))
                .ReturnsAsync((TokenResponse?)null);

            // Act

            var result =
                await _controller.Login(request);

            // Assert

            var unauthorizedResult =
                Assert.IsType<UnauthorizedObjectResult>(result);

            Assert.Equal(
                StatusCodes.Status401Unauthorized,
                unauthorizedResult.StatusCode);

            _mockAuthService.Verify(
                x => x.LoginAsync(request),
                Times.Once);
        }

        // =========================================================
        // REFRESH TOKEN - SUCCESS
        // =========================================================

        [Fact]
        public async Task RefreshToken_ShouldReturn200_WhenRefreshTokenIsValid()
        {
            // Arrange

            var request = new RefreshTokenRequest
            {
                RefreshToken = "valid-refresh-token"
            };

            var tokenResponse = new TokenResponse
            {
                AccessToken = "new-access-token",
                RefreshToken = "new-refresh-token",
                AccessTokenExpiresOn =
                    DateTime.UtcNow.AddMinutes(15),
                RefreshTokenExpiresOn =
                    DateTime.UtcNow.AddDays(30)
            };

            _mockAuthService
                .Setup(x => x.RefreshTokenAsync(request))
                .ReturnsAsync(tokenResponse);

            // Act

            var result =
                await _controller.RefreshToken(request);

            // Assert

            var okResult =
                Assert.IsType<OkObjectResult>(result);

            Assert.Equal(
                StatusCodes.Status200OK,
                okResult.StatusCode);

            Assert.Equal(
                tokenResponse,
                okResult.Value);

            _mockAuthService.Verify(
                x => x.RefreshTokenAsync(request),
                Times.Once);
        }

        // =========================================================
        // REFRESH TOKEN - INVALID
        // =========================================================

        [Fact]
        public async Task RefreshToken_ShouldReturn401_WhenRefreshTokenIsInvalid()
        {
            // Arrange

            var request = new RefreshTokenRequest
            {
                RefreshToken = "invalid-refresh-token"
            };

            _mockAuthService
                .Setup(x => x.RefreshTokenAsync(request))
                .ReturnsAsync((TokenResponse?)null);

            // Act

            var result =
                await _controller.RefreshToken(request);

            // Assert

            var unauthorizedResult =
                Assert.IsType<UnauthorizedObjectResult>(result);

            Assert.Equal(
                StatusCodes.Status401Unauthorized,
                unauthorizedResult.StatusCode);

            _mockAuthService.Verify(
                x => x.RefreshTokenAsync(request),
                Times.Once);
        }
    }
}
