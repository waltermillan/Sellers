namespace Core.Exceptions;

// Thrown when a requested record does not exist; the API returns 404
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

// Thrown when a request breaks a business rule; the API returns 400
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message) { }
}

// Thrown when a request clashes with existing data, such as a duplicated name; the API returns 409
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message) { }
}
