using SoftwareVersionTracker.Core.DTOs;
using SoftwareVersionTracker.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftwareVersionTracker.Core.Interfaces;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<Product?> GetByNameAsync(string name);
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);
}

public interface IProductVersionRepository
{
    Task<IEnumerable<ProductVersion>> GetByProductIdAsync(int productId);
    Task<PagedResponse<ProductVersion>> GetPagedByProductIdAsync(int productId, int page, int pageSize);
    Task<ProductVersion?> GetByProductAndVersionAsync(int productId, string version);
    Task AddAsync(ProductVersion version);
    Task AddRangeAsync(IEnumerable<ProductVersion> versions);
    Task<bool> ExistsAsync(int productId, string version);
}
