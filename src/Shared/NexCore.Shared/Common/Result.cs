namespace NexCore.Shared.Common;
public class Result<T>
{
    public bool IsSuccess { get; private set; }
    public T? Data { get; private set; }
    public string? Error { get; private set; }
    public int StatusCode { get; private set; }
    public List<string> ValidationErrors { get; private set; } = new();
    private Result() { }
    public static Result<T> Success(T data, int statusCode = 200) => new() { IsSuccess = true, Data = data, StatusCode = statusCode };
    public static Result<T> SuccessNoContent() => new() { IsSuccess = true, StatusCode = 204 };
    public static Result<T> Failure(string error, int statusCode = 400) => new() { IsSuccess = false, Error = error, StatusCode = statusCode };
    public static Result<T> ValidationFailure(List<string> errors) => new() { IsSuccess = false, ValidationErrors = errors, StatusCode = 422, Error = "Validasyon hatasi" };
    public static Result<T> NotFound(string error = "Kayit bulunamadi") => new() { IsSuccess = false, Error = error, StatusCode = 404 };
    public static Result<T> Unauthorized(string error = "Yetkisiz erisim") => new() { IsSuccess = false, Error = error, StatusCode = 401 };
    public static Result<T> Forbidden(string error = "Bu islem icin yetkiniz yok") => new() { IsSuccess = false, Error = error, StatusCode = 403 };
}
public class Result
{
    public bool IsSuccess { get; private set; }
    public string? Error { get; private set; }
    public int StatusCode { get; private set; }
    public List<string> ValidationErrors { get; private set; } = new();
    private Result() { }
    public static Result Success(int statusCode = 200) => new() { IsSuccess = true, StatusCode = statusCode };
    public static Result Failure(string error, int statusCode = 400) => new() { IsSuccess = false, Error = error, StatusCode = statusCode };
    public static Result NotFound(string error = "Kayit bulunamadi") => new() { IsSuccess = false, Error = error, StatusCode = 404 };
    public static Result ValidationFailure(List<string> errors) => new() { IsSuccess = false, ValidationErrors = errors, StatusCode = 422, Error = "Validasyon hatasi" };
}
