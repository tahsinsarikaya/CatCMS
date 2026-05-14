namespace CatCMS.ContentService.Domain.Exceptions
{
    public class ContentValidationException : Exception
    {
        public ContentValidationException(string message): base(message)
        {

        }
    }
}