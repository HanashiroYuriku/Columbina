namespace Columbina.Domain.Exceptions;

public abstract class ColumbinaException : Exception
{
    protected ColumbinaException(string message) : base(message) { }

    protected ColumbinaException(string message, Exception innerException) : base(message, innerException) { }
}

public class ConflictException : ColumbinaException
{
    public ConflictException(string message) : base(message) { }
    protected ConflictException(string message, Exception innerException) : base(message, innerException) { }
}

public class NotFoundException : ColumbinaException
{
    public NotFoundException(string message) : base(message) { }
    protected NotFoundException(string message, Exception innerException) : base(message, innerException) { }
}

public class UnauthorizedException : ColumbinaException
{
    public UnauthorizedException(string message) : base(message) { }
    protected UnauthorizedException(string message, Exception innerException) : base(message, innerException) { }
}