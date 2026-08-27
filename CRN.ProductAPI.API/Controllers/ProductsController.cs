using Application.DTOs;
using Application.DTOs.Common;
using Application.Interfaces;
using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CRN.ProductAPI.API.Controllers
{
    [Authorize]
    [ApiController]
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/products")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IValidator<ProductRequest> _createValidator;
        private readonly IValidator<ProductRequest> _updateValidator;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(
            IProductService productService,
            IValidator<ProductRequest> createValidator,
            IValidator<ProductRequest> updateValidator,
            ILogger<ProductsController> logger)
        {
            _productService = productService;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _logger = logger;
        }

        // GET: api/v1/products?pageNumber=1&pageSize=10
        [HttpGet]
        public async Task<IActionResult> GetProducts(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            _logger.LogInformation(
                "Get products request received. PageNumber: {PageNumber}, PageSize: {PageSize}",
                pageNumber,
                pageSize);

            if (pageNumber <= 0)
            {
                _logger.LogWarning(
                    "Invalid page number received. PageNumber: {PageNumber}",
                    pageNumber);

                return BadRequest(new ApiResponse<object>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "Page number must be greater than 0.",
                    Data = null,
                    TraceId = HttpContext.TraceIdentifier
                });
            }

            if (pageSize <= 0 || pageSize > 100)
            {
                _logger.LogWarning(
                    "Invalid page size received. PageSize: {PageSize}",
                    pageSize);

                return BadRequest(new ApiResponse<object>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "Page size must be between 1 and 100.",
                    Data = null,
                    TraceId = HttpContext.TraceIdentifier
                });
            }

            var result = await _productService.GetPagedAsync(
                pageNumber,
                pageSize);

            _logger.LogInformation(
                "Get products request completed successfully. TotalCount: {TotalCount}",
                result.TotalCount);

            return Ok(new ApiResponse<object>
            {
                StatusCode = StatusCodes.Status200OK,
                Message = "Products retrieved successfully.",
                Data = new
                {
                    products = result.Products,
                    pageNumber,
                    pageSize,
                    totalCount = result.TotalCount,
                    totalPages = (int)Math.Ceiling(
                        result.TotalCount / (double)pageSize)
                },
                TraceId = HttpContext.TraceIdentifier
            });
        }

        // GET: api/v1/products/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            _logger.LogInformation(
                "Get product request received. ProductId: {ProductId}",
                id);

            var product = await _productService.GetByIdAsync(id);

            if (product == null)
            {
                _logger.LogWarning(
                    "Get product failed. ProductId: {ProductId} was not found.",
                    id);

                return NotFound(new ApiResponse<object>
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = $"Product with ID {id} was not found.",
                    Data = null,
                    TraceId = HttpContext.TraceIdentifier
                });
            }

            return Ok(new ApiResponse<ProductResponse>
            {
                StatusCode = StatusCodes.Status200OK,
                Message = "Product retrieved successfully.",
                Data = product,
                TraceId = HttpContext.TraceIdentifier
            });
        }

        // POST: api/v1/products
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateProduct(
            [FromBody] ProductRequest request)
        {
            _logger.LogInformation(
                "Create product request received. ProductName: {ProductName}",
                request.ProductName);

            var validationResult =
                await _createValidator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                _logger.LogWarning(
                    "Create product validation failed. ProductName: {ProductName}",
                    request.ProductName);

                return BadRequest(new ApiResponse<IEnumerable<string>>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "Validation failed.",
                    Data = validationResult.Errors
                        .Select(x => x.ErrorMessage),
                    TraceId = HttpContext.TraceIdentifier
                });
            }

            var userName = User.Identity?.Name;

            var product = await _productService.CreateAsync(
                request,
                userName);

            _logger.LogInformation(
                "Create product request completed. ProductId: {ProductId}",
                product.Id);

            return CreatedAtAction(
                nameof(GetProduct),
                new { id = product.Id },
                new ApiResponse<ProductResponse>
                {
                    StatusCode = StatusCodes.Status201Created,
                    Message = "Product created successfully.",
                    Data = product,
                    TraceId = HttpContext.TraceIdentifier
                });
        }

        // PUT: api/v1/products/1
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProduct(
            int id,
            [FromBody] ProductRequest request)
        {
            _logger.LogInformation(
                "Update product request received. ProductId: {ProductId}",
                id);

            var validationResult =
                await _updateValidator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                _logger.LogWarning(
                    "Update product validation failed. ProductId: {ProductId}",
                    id);

                return BadRequest(new ApiResponse<IEnumerable<string>>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "Validation failed.",
                    Data = validationResult.Errors
                        .Select(x => x.ErrorMessage),
                    TraceId = HttpContext.TraceIdentifier
                });
            }

            var userName = User.Identity?.Name;

            var product = await _productService.UpdateAsync(
                id,
                request,
                userName);

            if (product == null)
            {
                _logger.LogWarning(
                    "Update product failed. ProductId: {ProductId} was not found.",
                    id);

                return NotFound(new ApiResponse<object>
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = $"Product with ID {id} was not found.",
                    Data = null,
                    TraceId = HttpContext.TraceIdentifier
                });
            }

            return Ok(new ApiResponse<ProductResponse>
            {
                StatusCode = StatusCodes.Status200OK,
                Message = "Product updated successfully.",
                Data = product,
                TraceId = HttpContext.TraceIdentifier
            });
        }

        // DELETE: api/v1/products/1
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            _logger.LogInformation(
                "Delete product request received. ProductId: {ProductId}",
                id);

            var userName = User.Identity?.Name;

            var deleted = await _productService.DeleteAsync(
                id,
                userName);

            if (!deleted)
            {
                _logger.LogWarning(
                    "Delete product failed. ProductId: {ProductId} was not found.",
                    id);

                return NotFound(new ApiResponse<object>
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = $"Product with ID {id} was not found.",
                    Data = null,
                    TraceId = HttpContext.TraceIdentifier
                });
            }

            _logger.LogInformation(
                "Delete product request completed successfully. ProductId: {ProductId}",
                id);

            return Ok(new ApiResponse<object>
            {
                StatusCode = StatusCodes.Status200OK,
                Message = "Product deleted successfully.",
                Data = null,
                TraceId = HttpContext.TraceIdentifier
            });
        }
    }
}