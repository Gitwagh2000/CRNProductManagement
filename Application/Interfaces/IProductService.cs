using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IProductService
    {
        Task<ProductResponse> CreateAsync(
        ProductRequest request,
        string? userName);

        Task<ProductResponse?> GetByIdAsync(int id);

        Task<(IEnumerable<ProductResponse> Products, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize);

        Task<ProductResponse?> UpdateAsync(
            int id,
            ProductRequest request,
            string? userName);

        Task<bool> DeleteAsync(int id, string? userName);
    }
}
