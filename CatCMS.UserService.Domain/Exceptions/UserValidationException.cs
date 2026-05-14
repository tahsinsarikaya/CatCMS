namespace CatCMS.UserService.Domain.Exceptions;

public class UserValidationException : Exception
{
    public UserValidationException(string message): base(message)
    {

    }
}