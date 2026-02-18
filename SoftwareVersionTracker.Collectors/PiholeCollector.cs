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

public class PiholeCollector : IVersionCollector
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<PiholeCollector> _logger;

    public string ProductName => "Pi-hole";

    public PiholeCollector(HttpClient httpClient, ILogger<PiholeCollector> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("SoftwareVersionTracker/1.0");
    }

    public async Task<IReadOnlyCollection<CollectedVersion>> CollectAsync()
    {
        try
        {
            var url = "https://api.github.com/repos/pi-hole/pi-hole/releases";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Не удалось получить релизы Pi-hole. Код: {StatusCode}", response.StatusCode);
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

                collectedVersions.Add(new CollectedVersion
                {
                    ProductName = ProductName,
                    Version = CleanVersion(release.TagName),
                    ReleaseDate = release.PublishedAt,
                    SourceUrl = release.HtmlUrl
                });
            }

            return collectedVersions.Take(20).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при сборе версий Pi-hole");
            return Array.Empty<CollectedVersion>();
        }
    }

    private string CleanVersion(string tagName)
    {
        if (tagName.StartsWith('v') || tagName.StartsWith('V'))
            return tagName[1..];

        return tagName;
    }
}
