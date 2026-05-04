namespace NexCore.Shared.Exceptions;
public class NexCoreException : Exception
{
    public int StatusCode { get; }
    public NexCoreException(string message, int statusCode = 400) : base(message) { StatusCode = statusCode; }
}
public class NotFoundException : NexCoreException
{
    public NotFoundException(string entityName, object key) : base($"{entityName} bulunamadi. (Id: {key})", 404) { }
    public NotFoundException(string message) : base(message, 404) { }
}
public class NexCoreValidationException : NexCoreException
{
    public List<string> Errors { get; }
    public NexCoreValidationException(List<string> errors) : base("Validasyon hatasi olustu.", 422) { Errors = errors; }
}
public class UnauthorizedException : NexCoreException
{
    public UnauthorizedException(string message = "Yetkisiz erisim.") : base(message, 401) { }
}
public class ForbiddenException : NexCoreException
{
    public ForbiddenException(string message = "Bu islem icin yetkiniz bulunmuyor.") : base(message, 403) { }
}
public class BusinessRuleException : NexCoreException
{
    public BusinessRuleException(string message) : base(message, 400) { }
}
