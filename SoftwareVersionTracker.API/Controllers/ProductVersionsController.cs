using Microsoft.AspNetCore.Mvc;
using SoftwareVersionTracker.Core.DTOs;
using SoftwareVersionTracker.Core.Interfaces;

namespace SoftwareVersionTracker.API.Controllers;

[ApiController]
[Route("api/products/{productId}/versions")]
public class ProductVersionsController : ControllerBase
{
    private readonly IProductVersionRepository _versionRepository;
    private readonly IProductRepository _productRepository;

    public ProductVersionsController(
        IProductVersionRepository versionRepository,
        IProductRepository productRepository)
    {
        _versionRepository = versionRepository;
        _productRepository = productRepository;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<ProductVersionDto>>> GetVersions(
        int productId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var product = await _productRepository.GetByIdAsync(productId);
        if (product == null)
            return NotFound($"Продукт с id {productId} не найден");

        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 20;

        var pagedResult = await _versionRepository
            .GetPagedByProductIdAsync(productId, page, pageSize);

        var dtos = pagedResult.Items.Select(v => new ProductVersionDto
        {
            Id = v.Id,
            Version = v.Version,
            ReleaseDate = v.ReleaseDate,
            SourceUrl = v.SourceUrl
        }).ToList();

        var response = new PagedResponse<ProductVersionDto>(
            pagedResult.Total,
            pagedResult.Page,
            pagedResult.PageSize,
            dtos
        );

        return Ok(response);
    }
}
