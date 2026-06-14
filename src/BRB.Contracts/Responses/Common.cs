namespace BRB.Contracts.Responses;

public sealed record ApiResponse<T>(
    bool Success,
    T? Data,
    List<ApiError>? Errors = null)
{
    public static ApiResponse<T> Ok(T data) => new(true, data);
    public static ApiResponse<T> Fail(string error, string? code = null) =>
        new(false, default, [new ApiError(code ?? "ERROR", error)]);
}

public sealed record ApiError(
    string Code,
    string Message,
    string? Field = null);

public sealed record PagedResponse<T>(
    List<T> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages);
