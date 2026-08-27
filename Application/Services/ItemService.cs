using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ItemService : IItemService
    {
        private readonly IItemRepository _itemRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ItemService(
            IItemRepository itemRepository,
            IProductRepository productRepository,
            IUnitOfWork unitOfWork)
        {
            _itemRepository = itemRepository;
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ItemResponse?> GetByIdAsync(int id)
        {
            var item = await _itemRepository.GetByIdAsync(id);

            return item == null ? null : MapToResponse(item);
        }

        public async Task<IEnumerable<ItemResponse>> GetByProductIdAsync(
            int productId)
        {
            var items = await _itemRepository.GetByProductIdAsync(productId);

            return items.Select(MapToResponse).ToList();
        }

        public async Task<ItemResponse?> CreateAsync(
            CreateItemRequest request)
        {
            // Verify that Product exists
            var productExists = await _productRepository.ExistsAsync(
                request.ProductId);

            if (!productExists)
            {
                return null;
            }

            var item = new Item
            {
                ProductId = request.ProductId,
                Quantity = request.Quantity
            };

            await _itemRepository.AddAsync(item);
            await _unitOfWork.SaveChangesAsync();

            return MapToResponse(item);
        }

        public async Task<ItemResponse?> UpdateAsync(
            int id,
            UpdateItemRequest request)
        {
            var item = await _itemRepository.GetByIdAsync(id);

            if (item == null)
            {
                return null;
            }

            item.Quantity = request.Quantity;

            await _itemRepository.UpdateAsync(item);
            await _unitOfWork.SaveChangesAsync();

            return MapToResponse(item);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _itemRepository.GetByIdAsync(id);

            if (item == null)
            {
                return false;
            }

            await _itemRepository.DeleteAsync(item);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private static ItemResponse MapToResponse(Item item)
        {
            return new ItemResponse
            {
                Id = item.Id,
                ProductId = item.ProductId,
                Quantity = item.Quantity
            };
        }
    }
}
