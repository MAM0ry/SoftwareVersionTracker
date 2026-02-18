using Microsoft.AspNetCore.Mvc;
using SoftwareVersionTracker.Core.DTOs;
using SoftwareVersionTracker.Core.Interfaces;

namespace SoftwareVersionTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _productRepository;

    public ProductsController(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
    {
        var products = await _productRepository.GetAllAsync();

        var dtos = products.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Vendor = p.Vendor,
            SourceUrl = p.SourceUrl,
            VersionCount = p.Versions.Count
        }).ToList();

        return Ok(dtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            return NotFound();

        var dto = new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Vendor = product.Vendor,
            SourceUrl = product.SourceUrl,
            VersionCount = product.Versions.Count
        };

        return Ok(dto);
    }
}
