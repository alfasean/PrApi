namespace TaskApi.Application.Common;

public class PaginatedRequest
{
    public int Page { get; set; }
    public int Size { get; set; }
    public string? Filters { get; set; }
    public string? Sort { get; set; }
}