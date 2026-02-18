using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftwareVersionTracker.Core.Interfaces;

public class CollectedVersion
{
    public string ProductName { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public DateTime ReleaseDate { get; set; }
    public string SourceUrl { get; set; } = string.Empty;
}

public interface IVersionCollector
{
    string ProductName { get; }
    Task<IReadOnlyCollection<CollectedVersion>> CollectAsync();
}