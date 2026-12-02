namespace MiniShop.Common;

public class Result<T>
{
    public bool IsSuccess { get; }
    public string? Message { get; }
    public T? Data { get; }

    private Result(bool isSuccess, string? message, T? data)
    {
        IsSuccess = isSuccess;
        Message = message;
        Data = data;
    }

    public static Result<T> Success(T? data = default, string? message = null)
    {
        return new Result<T>(true, message, data);
    }

    public static Result<T> Failure(string message, T? data = default)
    {
        return new Result<T>(false, message, data);
    }
}
