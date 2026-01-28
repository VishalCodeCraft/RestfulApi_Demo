namespace RestfulApi.Models.DTOs;

/// <summary>
/// Generic paged response wrapper.
/// REST Principle: Pagination is a common pattern in REST APIs to handle
/// large collections. This wrapper provides metadata about the pagination
/// state, allowing clients to implement proper pagination controls.
/// The data property is generic to support different view types.
/// </summary>
public class PagedResponse<T>
{
    public IEnumerable<T> Data { get; set; } = new List<T>();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}
