namespace TaskApi.Api.Common;

public class PaginationParam
{
    public int Page { get; set; }
    public int Size { get; set; }
    public string? Search { get; set; }
    public string? Filters { get; set; }
    public string? Sort { get; set; }
}