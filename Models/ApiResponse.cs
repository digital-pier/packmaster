namespace PackMaster.Models;

public record ApiResponse<T>(T? Data, string? Error, bool Success)
{
    public static ApiResponse<T> Ok(T data) => new(data, null, true);
    public static ApiResponse<T> Fail(string error) => new(default, error, false);
}
