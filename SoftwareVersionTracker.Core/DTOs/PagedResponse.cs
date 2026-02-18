using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftwareVersionTracker.Core.DTOs;

public class PagedResponse<T>
{
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public IReadOnlyCollection<T> Items { get; set; } = new List<T>();

    public PagedResponse(int total, int page, int pageSize, IReadOnlyCollection<T> items)
    {
        Total = total;
        Page = page;
        PageSize = pageSize;
        Items = items;
    }
}
