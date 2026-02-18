using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SoftwareVersionTracker.Core.DTOs;
using SoftwareVersionTracker.Core.Entities;
using SoftwareVersionTracker.Core.Interfaces;

namespace SoftwareVersionTracker.Infrastructure.Repositories;

public class ProductVersionRepository : IProductVersionRepository
{
    private readonly AppDbContext _context;

    public ProductVersionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProductVersion>> GetByProductIdAsync(int productId)
    {
        return await _context.ProductVersions
            .Where(v => v.ProductId == productId)
            .OrderByDescending(v => v.ReleaseDate)
            .ToListAsync();
    }

    public async Task<PagedResponse<ProductVersion>> GetPagedByProductIdAsync(int productId, int page, int pageSize)
    {
        var query = _context.ProductVersions
            .Where(v => v.ProductId == productId);

        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(v => v.ReleaseDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResponse<ProductVersion>(total, page, pageSize, items);
    }

    public async Task<ProductVersion?> GetByProductAndVersionAsync(int productId, string version)
    {
        return await _context.ProductVersions
            .FirstOrDefaultAsync(v => v.ProductId == productId && v.Version == version);
    }

    public async Task AddAsync(ProductVersion version)
    {
        await _context.ProductVersions.AddAsync(version);
        await _context.SaveChangesAsync();
    }

    public async Task AddRangeAsync(IEnumerable<ProductVersion> versions)
    {
        await _context.ProductVersions.AddRangeAsync(versions);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(int productId, string version)
    {
        return await _context.ProductVersions
            .AnyAsync(v => v.ProductId == productId && v.Version == version);
    }
}