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

public class JoomlaCollector : IVersionCollector
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<JoomlaCollector> _logger;

    public string ProductName => "Joomla!";

    public JoomlaCollector(HttpClient httpClient, ILogger<JoomlaCollector> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("SoftwareVersionTracker/1.0");
    }

    public async Task<IReadOnlyCollection<CollectedVersion>> CollectAsync()
    {
        try
        {
            var url = "https://api.github.com/repos/joomla/joomla-cms/releases";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Не удалось получить релизы Joomla. Код: {StatusCode}", response.StatusCode);
                return Array.Empty<CollectedVersion>();
            }

            var json = await response.Content.ReadAsStringAsync();
            var releases = JsonSerializer.Deserialize<List<GitHubRelease>>(json);

            if (releases == null)
                return Array.Empty<CollectedVersion>();

            var collectedVersions = new List<CollectedVersion>();

            foreach (var release in releases)
            {
                if (release.Prerelease)
                    continue;

                // Joomla имеет теги вида "Joomla-4.0.0"
                collectedVersions.Add(new CollectedVersion
                {
                    ProductName = ProductName,
                    Version = CleanJoomlaVersion(release.TagName),
                    ReleaseDate = release.PublishedAt,
                    SourceUrl = release.HtmlUrl
                });
            }

            return collectedVersions.Take(30).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при сборе версий Joomla");
            return Array.Empty<CollectedVersion>();
        }
    }

    private string CleanJoomlaVersion(string tagName)
    {
        // Убираем "Joomla-" в начале
        if (tagName.StartsWith("Joomla-"))
            return tagName[7..];

        // Убираем "v" в начале
        if (tagName.StartsWith('v') || tagName.StartsWith('V'))
            return tagName[1..];

        return tagName;
    }
}
