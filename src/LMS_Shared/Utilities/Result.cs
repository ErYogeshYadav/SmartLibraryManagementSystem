namespace LMS_Shared.Utilities;

/// <summary>
/// Result wrapper for API responses
/// </summary>
public class Result<T>
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public T? Data { get; set; }
    public Dictionary<string, string[]>? Errors { get; set; }
    public string? ErrorCode { get; set; }
    public int StatusCode { get; set; }

    public Result()
    {
    }

    public static Result<T> SuccessResult(T data, string message = "Operation successful", int statusCode = 200)
    {
        return new Result<T>
        {
            Success = true,
            Message = message,
            Data = data,
            StatusCode = statusCode
        };
    }

    public static Result<T> FailureResult(string message, int statusCode = 400, string? errorCode = null, Dictionary<string, string[]>? errors = null)
    {
        return new Result<T>
        {
            Success = false,
            Message = message,
            StatusCode = statusCode,
            ErrorCode = errorCode,
            Errors = errors
        };
    }
}

/// <summary>
/// Paginated result
/// </summary>
public class PaginatedResult<T>
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public IEnumerable<T>? Data { get; set; }
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public int StatusCode { get; set; }

    public static PaginatedResult<T> SuccessResult(
        IEnumerable<T> data,
        int totalCount,
        int pageNumber,
        int pageSize,
        string message = "Operation successful")
    {
        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
        return new PaginatedResult<T>
        {
            Success = true,
            Message = message,
            Data = data,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = totalPages,
            StatusCode = 200
        };
    }
}
