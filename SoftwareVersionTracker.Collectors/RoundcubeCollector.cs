using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SoftwareVersionTracker.Core.Interfaces;
using System.Text.Json;
using SoftwareVersionTracker.Collectors.GitHub;

namespace SoftwareVersionTracker.Collectors;

public class RoundcubeCollector : IVersionCollector
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<RoundcubeCollector> _logger;

    // Это название вашего продукта
    public string ProductName => "Roundcube";

    public RoundcubeCollector(HttpClient httpClient, ILogger<RoundcubeCollector> logger)
    {
        _httpClient = httpClient;
        _logger = logger;

        // Настраиваем заголовки для GitHub API
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("SoftwareVersionTracker/1.0");
        _httpClient.DefaultRequestHeaders.Add("Accept", "application/vnd.github.v3+json");
    }

    public async Task<IReadOnlyCollection<CollectedVersion>> CollectAsync()
    {
        try
        {
            // URL для получения релизов Roundcube с GitHub
            var url = "https://api.github.com/repos/roundcube/roundcubemail/releases";

            // Делаем запрос к GitHub API
            var response = await _httpClient.GetAsync(url);

            // Проверяем, успешен ли запрос
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Не удалось получить релизы Roundcube. Код: {StatusCode}", response.StatusCode);
                return Array.Empty<CollectedVersion>();
            }

            // Читаем ответ как строку JSON
            var json = await response.Content.ReadAsStringAsync();

            // Преобразуем JSON в список объектов GitHubRelease
            var releases = JsonSerializer.Deserialize<List<GitHubRelease>>(json);

            if (releases == null)
                return Array.Empty<CollectedVersion>();

            // Преобразуем релизы в наш формат
            var collectedVersions = new List<CollectedVersion>();

            foreach (var release in releases)
            {
                // Пропускаем пре-релизы (бета, альфа версии)
                if (release.Prerelease)
                    continue;

                // Создаем объект CollectedVersion
                var collectedVersion = new CollectedVersion
                {
                    ProductName = ProductName,
                    Version = CleanVersion(release.TagName),
                    ReleaseDate = release.PublishedAt,
                    SourceUrl = release.HtmlUrl
                };

                collectedVersions.Add(collectedVersion);
            }

            // Возвращаем максимум 30 последних релизов
            return collectedVersions.Take(30).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при сборе версий Roundcube");
            return Array.Empty<CollectedVersion>();
        }
    }

    // Метод для очистки версии от префиксов
    private string CleanVersion(string tagName)
    {
        // Убираем "v" в начале, если есть
        if (tagName.StartsWith('v') || tagName.StartsWith('V'))
            return tagName[1..];

        return tagName;
    }
}