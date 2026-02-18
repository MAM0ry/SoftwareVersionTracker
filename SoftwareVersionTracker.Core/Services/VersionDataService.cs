using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SoftwareVersionTracker.Core.Entities;
using SoftwareVersionTracker.Core.Interfaces;

namespace SoftwareVersionTracker.Core.Services;

public class VersionDataService
{
    private readonly IProductRepository _productRepository;
    private readonly IProductVersionRepository _versionRepository;
    private readonly ILogger<VersionDataService> _logger;

    public VersionDataService(
        IProductRepository productRepository,   
        IProductVersionRepository versionRepository,
        ILogger<VersionDataService> logger)
    {
        _productRepository = productRepository;
        _versionRepository = versionRepository;
        _logger = logger;
    }

    public async Task ProcessCollectedVersionsAsync(IReadOnlyCollection<CollectedVersion> collectedVersions)
    {
        if (!collectedVersions.Any())
        {
            _logger.LogWarning("Нет собранных версий для обработки");
            return;
        }

        var productName = collectedVersions.First().ProductName;

        _logger.LogInformation("Начинаю обработку версий для продукта: {ProductName}", productName);

        try
        {
            // 1. Ищем продукт в базе данных
            var product = await _productRepository.GetByNameAsync(productName);

            // 2. Если продукт не найден - создаем новый
            if (product == null)
            {
                product = new Product
                {
                    Name = productName,
                    Vendor = GetVendorByProductName(productName),
                    SourceUrl = collectedVersions.First().SourceUrl,
                    CreatedAt = DateTime.UtcNow
                };

                await _productRepository.AddAsync(product);
                _logger.LogInformation("Создан новый продукт: {ProductName} (ID: {ProductId})",
                    productName, product.Id);
            }

            // 3. Фильтруем только новые версии
            var newVersions = new List<ProductVersion>();
            var skippedCount = 0;

            foreach (var collected in collectedVersions)
            {
                // Проверяем, существует ли версия в базе
                var exists = await _versionRepository.ExistsAsync(product.Id, collected.Version);

                if (!exists)
                {
                    newVersions.Add(new ProductVersion
                    {
                        ProductId = product.Id,
                        Version = collected.Version,
                        ReleaseDate = collected.ReleaseDate,
                        SourceUrl = collected.SourceUrl,
                        CreatedAt = DateTime.UtcNow
                    });
                }
                else
                {
                    skippedCount++;
                }
            }

            // 4. Сохраняем новые версии в базу
            if (newVersions.Any())
            {
                await _versionRepository.AddRangeAsync(newVersions);
                _logger.LogInformation(
                    "Добавлено {NewCount} новых версий для {ProductName}. Пропущено {SkippedCount} существующих версий.",
                    newVersions.Count, productName, skippedCount);
            }
            else
            {
                _logger.LogInformation(
                    "Нет новых версий для {ProductName}. Все {TotalCount} версий уже существуют в базе.",
                    productName, collectedVersions.Count);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обработке версий для продукта {ProductName}", productName);
            throw;
        }
    }

    public async Task<Product?> GetOrCreateProductAsync(string productName, string defaultSourceUrl)
    {
        var product = await _productRepository.GetByNameAsync(productName);

        if (product == null)
        {
            product = new Product
            {
                Name = productName,
                Vendor = GetVendorByProductName(productName),
                SourceUrl = defaultSourceUrl,
                CreatedAt = DateTime.UtcNow
            };

            await _productRepository.AddAsync(product);
            _logger.LogInformation("Создан продукт: {ProductName}", productName);
        }

        return product;
    }

    public async Task<bool> VersionExistsAsync(int productId, string version)
    {
        return await _versionRepository.ExistsAsync(productId, version);
    }

    public async Task AddVersionAsync(int productId, string version, DateTime releaseDate, string sourceUrl)
    {
        var productVersion = new ProductVersion
        {
            ProductId = productId,
            Version = version,
            ReleaseDate = releaseDate,
            SourceUrl = sourceUrl,
            CreatedAt = DateTime.UtcNow
        };

        await _versionRepository.AddAsync(productVersion);
    }

    public async Task<int> GetProductIdByNameAsync(string productName)
    {
        var product = await _productRepository.GetByNameAsync(productName);
        return product?.Id ?? 0;
    }

    private string GetVendorByProductName(string productName)
    {
        // Сопоставляем название продукта с вендором
        return productName switch
        {
            "Roundcube" => "Roundcube Team",
            "Asterisk" => "Digium/Sangoma",
            "Joomla!" => "Joomla Project",
            "Pi-hole" => "Pi-hole Team",
            "Harbor" => "VMware/CNCF",
            _ => "Unknown"
        };
    }

    public async Task CleanupOldVersionsAsync(int daysToKeep = 365)
    {
        try
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-daysToKeep);

            // Здесь будет логика удаления старых версий
            // Например: удаление версий старше года
            _logger.LogInformation("Запущена очистка версий старше {Days} дней", daysToKeep);

            // Реализуйте этот метод позже
            // await _versionRepository.DeleteOldVersionsAsync(cutoffDate);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при очистке старых версий");
        }
    }
}
