namespace ReWorn.Common.Dto;

public record PagedSearchSortDto(
    int? PageNumber,
    int? PageSize,
    string? Search,
    string? SortBy,
    bool SortAscending = true);
