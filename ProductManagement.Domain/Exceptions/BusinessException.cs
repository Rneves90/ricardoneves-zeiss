namespace ProductManagement.Domain.Exceptions;

public class BusinessException : CustomException
{
    public BusinessException(string message) : base(message) { }
}
