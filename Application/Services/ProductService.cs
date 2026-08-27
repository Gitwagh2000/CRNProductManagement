using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ProductService> _logger;

        public ProductService(
            IProductRepository productRepository,
            IUnitOfWork unitOfWork,
            ILogger<ProductService> logger)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ProductResponse> CreateAsync(
            ProductRequest request,
            string? userName)
        {
            _logger.LogInformation(
                "Creating product. ProductName: {ProductName}, CreatedBy: {CreatedBy}",
                request.ProductName,
                userName);

            var product = new Product
            {
                ProductName = request.ProductName,
                CreatedBy = userName,
                CreatedOn = DateTime.UtcNow,
                IsActive = true,
                IsDeleted = false
            };

            await _productRepository.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation(
                "Product created successfully. ProductId: {ProductId}, ProductName: {ProductName}",
                product.Id,
                product.ProductName);

            return MapToResponse(product);
        }

        public async Task<ProductResponse?> GetByIdAsync(int id)
        {
            _logger.LogInformation(
                "Getting product by Id. ProductId: {ProductId}",
                id);

            var product = await _productRepository.GetByIdAsync(id);

            if (product == null)
            {
                _logger.LogWarning(
                    "Product not found. ProductId: {ProductId}",
                    id);

                return null;
            }

            _logger.LogInformation(
                "Product retrieved successfully. ProductId: {ProductId}",
                id);

            return MapToResponse(product);
        }

        public async Task<(IEnumerable<ProductResponse> Products, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize)
        {
            _logger.LogInformation(
                "Getting products with pagination. PageNumber: {PageNumber}, PageSize: {PageSize}",
                pageNumber,
                pageSize);

            var result = await _productRepository.GetPagedAsync(
                pageNumber,
                pageSize);

            var products = result.Products
                .Select(MapToResponse)
                .ToList();

            _logger.LogInformation(
                "Products retrieved successfully. PageNumber: {PageNumber}, PageSize: {PageSize}, TotalCount: {TotalCount}",
                pageNumber,
                pageSize,
                result.TotalCount);

            return (products, result.TotalCount);
        }

        public async Task<ProductResponse?> UpdateAsync(
            int id,
            ProductRequest request,
            string? userName)
        {
            _logger.LogInformation(
                "Updating product. ProductId: {ProductId}, UpdatedBy: {UpdatedBy}",
                id,
                userName);

            var product = await _productRepository.GetByIdAsync(id);

            if (product == null)
            {
                _logger.LogWarning(
                    "Product update failed because product was not found. ProductId: {ProductId}",
                    id);

                return null;
            }

            product.ProductName = request.ProductName;
            product.UpdatedBy = userName;
            product.UpdatedOn = DateTime.UtcNow;

            await _productRepository.UpdateAsync(product);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation(
                "Product updated successfully. ProductId: {ProductId}, UpdatedBy: {UpdatedBy}",
                id,
                userName);

            return MapToResponse(product);
        }

        public async Task<bool> DeleteAsync(
            int id,
            string? userName)
        {
            _logger.LogInformation(
                "Deleting product. ProductId: {ProductId}, DeletedBy: {DeletedBy}",
                id,
                userName);

            var product = await _productRepository.GetByIdAsync(id);

            if (product == null)
            {
                _logger.LogWarning(
                    "Product deletion failed because product was not found. ProductId: {ProductId}",
                    id);

                return false;
            }

            product.IsDeleted = true;
            product.IsActive = false;
            product.UpdatedBy = userName;
            product.UpdatedOn = DateTime.UtcNow;

            await _productRepository.DeleteAsync(product);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation(
                "Product deleted successfully. ProductId: {ProductId}, DeletedBy: {DeletedBy}",
                id,
                userName);

            return true;
        }

        private static ProductResponse MapToResponse(Product product)
        {
            return new ProductResponse
            {
                Id = product.Id,
                ProductName = product.ProductName,
                CreatedBy = product.CreatedBy,
                CreatedOn = product.CreatedOn,
                UpdatedBy = product.UpdatedBy,
                UpdatedOn = product.UpdatedOn,
                IsActive = product.IsActive
            };
        }
    }
}