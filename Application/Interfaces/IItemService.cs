using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IItemService 
    {
        Task<ItemResponse?> GetByIdAsync(int id);

        Task<IEnumerable<ItemResponse>> GetByProductIdAsync(int productId);

        Task<ItemResponse?> CreateAsync(CreateItemRequest request);

        Task<ItemResponse?> UpdateAsync(
            int id,
            UpdateItemRequest request);

        Task<bool> DeleteAsync(int id);
    }
}
