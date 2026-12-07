namespace Columbina.Domain.Exceptions;

public abstract class ColumbinaException : Exception
{
    protected ColumbinaException(string message) : base(message) { }

    protected ColumbinaException(string message, Exception innerException) : base(message, innerException) { }
}

// Data Conflict exception
public class ConflictException : ColumbinaException
{
    public ConflictException(string message) : base(message) { }
    protected ConflictException(string message, Exception innerException) : base(message, innerException) { }
}

// Data Not Found exeption
public class NotFoundException : ColumbinaException
{
    public NotFoundException(string message) : base(message) { }
    protected NotFoundException(string message, Exception innerException) : base(message, innerException) { }
}

// Unauthorized User exception
public class UnauthorizedException : ColumbinaException
{
    public UnauthorizedException(string message) : base(message) { }
    protected UnauthorizedException(string message, Exception innerException) : base(message, innerException) { }
}
