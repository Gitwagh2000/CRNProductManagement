using Application.DTOs;
using Application.Interfaces;
using CRN.ProductAPI.API.Controllers;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace API.Tests
{
    public class ProductsControllerTests
    {
        private readonly Mock<IProductService> _mockProductService;
        private readonly Mock<IValidator<ProductRequest>> _mockCreateValidator;
        private readonly Mock<IValidator<ProductRequest>> _mockUpdateValidator;
        private readonly Mock<ILogger<ProductsController>> _mockLogger;

        private readonly ProductsController _controller;

        public ProductsControllerTests()
        {
            _mockProductService = new Mock<IProductService>();

            _mockCreateValidator =
                new Mock<IValidator<ProductRequest>>();

            _mockUpdateValidator =
                new Mock<IValidator<ProductRequest>>();

            _mockLogger =
                new Mock<ILogger<ProductsController>>();

            _controller = new ProductsController(
                _mockProductService.Object,
                _mockCreateValidator.Object,
                _mockUpdateValidator.Object,
                _mockLogger.Object);

            // Required because your controller uses HttpContext.TraceIdentifier
            var httpContext = new DefaultHttpContext();

            httpContext.TraceIdentifier = "test-trace-id";

            _controller.ControllerContext =
                new ControllerContext
                {
                    HttpContext = httpContext
                };
        }

        // ---------------------------------------------------------
        // GET ALL PRODUCTS
        // ---------------------------------------------------------

        [Fact]
        public async Task GetProducts_ShouldReturn200_WhenProductsExist()
        {
            // Arrange

            var products = new List<ProductResponse>
            {
                new ProductResponse
                {
                    Id = 1,
                    ProductName = "Laptop",
                    CreatedBy = "admin",
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                },

                new ProductResponse
                {
                    Id = 2,
                    ProductName = "Charger",
                    CreatedBy = "admin",
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                }
            };

            _mockProductService
                .Setup(x => x.GetPagedAsync(1, 10))
                .ReturnsAsync((products, 2));

            // Act

            var result = await _controller.GetProducts(1, 10);

            // Assert

            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.Equal(
                StatusCodes.Status200OK,
                okResult.StatusCode);
        }

        // ---------------------------------------------------------
        // GET ALL PRODUCTS - INVALID PAGE NUMBER
        // ---------------------------------------------------------

        [Fact]
        public async Task GetProducts_ShouldReturn400_WhenPageNumberIsInvalid()
        {
            // Act

            var result =
                await _controller.GetProducts(0, 10);

            // Assert

            var badRequest =
                Assert.IsType<BadRequestObjectResult>(result);

            Assert.Equal(
                StatusCodes.Status400BadRequest,
                badRequest.StatusCode);
        }

        // ---------------------------------------------------------
        // GET ALL PRODUCTS - INVALID PAGE SIZE
        // ---------------------------------------------------------

        [Fact]
        public async Task GetProducts_ShouldReturn400_WhenPageSizeIsInvalid()
        {
            // Act

            var result =
                await _controller.GetProducts(1, 101);

            // Assert

            var badRequest =
                Assert.IsType<BadRequestObjectResult>(result);

            Assert.Equal(
                StatusCodes.Status400BadRequest,
                badRequest.StatusCode);
        }

        // ---------------------------------------------------------
        // GET PRODUCT BY ID - SUCCESS
        // ---------------------------------------------------------

        [Fact]
        public async Task GetProduct_ShouldReturn200_WhenProductExists()
        {
            // Arrange

            var product = new ProductResponse
            {
                Id = 1,
                ProductName = "Laptop",
                CreatedBy = "admin",
                CreatedOn = DateTime.UtcNow,
                IsActive = true
            };

            _mockProductService
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(product);

            // Act

            var result =
                await _controller.GetProduct(1);

            // Assert

            var okResult =
                Assert.IsType<OkObjectResult>(result);

            Assert.Equal(
                StatusCodes.Status200OK,
                okResult.StatusCode);
        }

        // ---------------------------------------------------------
        // GET PRODUCT BY ID - NOT FOUND
        // ---------------------------------------------------------

        [Fact]
        public async Task GetProduct_ShouldReturn404_WhenProductDoesNotExist()
        {
            // Arrange

            _mockProductService
                .Setup(x => x.GetByIdAsync(99))
                .ReturnsAsync((ProductResponse?)null);

            // Act

            var result =
                await _controller.GetProduct(99);

            // Assert

            var notFoundResult =
                Assert.IsType<NotFoundObjectResult>(result);

            Assert.Equal(
                StatusCodes.Status404NotFound,
                notFoundResult.StatusCode);
        }

        // ---------------------------------------------------------
        // CREATE PRODUCT - SUCCESS
        // ---------------------------------------------------------

        [Fact]
        public async Task CreateProduct_ShouldReturn201_WhenProductIsCreated()
        {
            // Arrange

            var request = new ProductRequest
            {
                ProductName = "Laptop"
            };

            var product = new ProductResponse
            {
                Id = 1,
                ProductName = "Laptop",
                CreatedBy = "admin",
                CreatedOn = DateTime.UtcNow,
                IsActive = true
            };

            // Validation succeeds
            _mockCreateValidator
                .Setup(x => x.ValidateAsync(
                    request,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(
                    new FluentValidation.Results.ValidationResult());

            _mockProductService
                .Setup(x => x.CreateAsync(
                    request,
                    It.IsAny<string?>()))
                .ReturnsAsync(product);

            // Act

            var result =
                await _controller.CreateProduct(request);

            // Assert

            var createdResult =
                Assert.IsType<CreatedAtActionResult>(result);

            Assert.Equal(
                StatusCodes.Status201Created,
                createdResult.StatusCode);
        }

        // ---------------------------------------------------------
        // CREATE PRODUCT - VALIDATION FAILED
        // ---------------------------------------------------------

        [Fact]
        public async Task CreateProduct_ShouldReturn400_WhenValidationFails()
        {
            // Arrange

            var request = new ProductRequest
            {
                ProductName = ""
            };

            var validationErrors =
                new List<FluentValidation.Results.ValidationFailure>
                {
                    new FluentValidation.Results.ValidationFailure(
                        "ProductName",
                        "Product name is required.")
                };

            var validationResult =
                new FluentValidation.Results.ValidationResult(
                    validationErrors);

            _mockCreateValidator
                .Setup(x => x.ValidateAsync(
                    request,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(validationResult);

            // Act

            var result =
                await _controller.CreateProduct(request);

            // Assert

            var badRequest =
                Assert.IsType<BadRequestObjectResult>(result);

            Assert.Equal(
                StatusCodes.Status400BadRequest,
                badRequest.StatusCode);

            // Service should NOT be called when validation fails
            _mockProductService.Verify(
                x => x.CreateAsync(
                    It.IsAny<ProductRequest>(),
                    It.IsAny<string?>()),
                Times.Never);
        }

        // ---------------------------------------------------------
        // UPDATE PRODUCT - SUCCESS
        // ---------------------------------------------------------

        [Fact]
        public async Task UpdateProduct_ShouldReturn200_WhenProductIsUpdated()
        {
            // Arrange

            var request = new ProductRequest
            {
                ProductName = "Updated Laptop"
            };

            var product = new ProductResponse
            {
                Id = 1,
                ProductName = "Updated Laptop",
                CreatedBy = "admin",
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = "admin",
                UpdatedOn = DateTime.UtcNow,
                IsActive = true
            };

            _mockUpdateValidator
                .Setup(x => x.ValidateAsync(
                    request,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(
                    new FluentValidation.Results.ValidationResult());

            _mockProductService
                .Setup(x => x.UpdateAsync(
                    1,
                    request,
                    It.IsAny<string?>()))
                .ReturnsAsync(product);

            // Act

            var result =
                await _controller.UpdateProduct(1, request);

            // Assert

            var okResult =
                Assert.IsType<OkObjectResult>(result);

            Assert.Equal(
                StatusCodes.Status200OK,
                okResult.StatusCode);
        }

        // ---------------------------------------------------------
        // UPDATE PRODUCT - NOT FOUND
        // ---------------------------------------------------------

        [Fact]
        public async Task UpdateProduct_ShouldReturn404_WhenProductDoesNotExist()
        {
            // Arrange

            var request = new ProductRequest
            {
                ProductName = "Updated Laptop"
            };

            _mockUpdateValidator
                .Setup(x => x.ValidateAsync(
                    request,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(
                    new FluentValidation.Results.ValidationResult());

            _mockProductService
                .Setup(x => x.UpdateAsync(
                    99,
                    request,
                    It.IsAny<string?>()))
                .ReturnsAsync((ProductResponse?)null);

            // Act

            var result =
                await _controller.UpdateProduct(99, request);

            // Assert

            var notFoundResult =
                Assert.IsType<NotFoundObjectResult>(result);

            Assert.Equal(
                StatusCodes.Status404NotFound,
                notFoundResult.StatusCode);
        }

        // ---------------------------------------------------------
        // DELETE PRODUCT - SUCCESS
        // ---------------------------------------------------------

        [Fact]
        public async Task DeleteProduct_ShouldReturn200_WhenProductIsDeleted()
        {
            // Arrange

            _mockProductService
                .Setup(x => x.DeleteAsync(
                    1,
                    It.IsAny<string?>()))
                .ReturnsAsync(true);

            // Act

            var result =
                await _controller.DeleteProduct(1);

            // Assert

            var okResult =
                Assert.IsType<OkObjectResult>(result);

            Assert.Equal(
                StatusCodes.Status200OK,
                okResult.StatusCode);
        }

        // ---------------------------------------------------------
        // DELETE PRODUCT - NOT FOUND
        // ---------------------------------------------------------

        [Fact]
        public async Task DeleteProduct_ShouldReturn404_WhenProductDoesNotExist()
        {
            // Arrange

            _mockProductService
                .Setup(x => x.DeleteAsync(
                    99,
                    It.IsAny<string?>()))
                .ReturnsAsync(false);

            // Act

            var result =
                await _controller.DeleteProduct(99);

            // Assert

            var notFoundResult =
                Assert.IsType<NotFoundObjectResult>(result);

            Assert.Equal(
                StatusCodes.Status404NotFound,
                notFoundResult.StatusCode);
        }
    }
}