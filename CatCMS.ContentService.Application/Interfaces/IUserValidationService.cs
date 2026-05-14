
namespace CatCMS.ContentService.Application.Interfaces
{
    public interface IUserValidationService
    {
        Task<bool> UserExistsAsync(Guid userId);
    }
}
