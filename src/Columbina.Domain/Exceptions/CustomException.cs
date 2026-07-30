namespace Columbina.Domain.Exceptions;

public abstract class ColumbinaException : Exception
{
    protected ColumbinaException(string message) : base(message) {}
}

public class ConflictException : ColumbinaException
{
    public ConflictException(string message) : base(message) {}
}

public class NotFoundException : ColumbinaException
{
    public NotFoundException(string message) : base(message) {}
}

public class UnauthorizedException : ColumbinaException
{
    public UnauthorizedException(string message) : base(message) {}
}