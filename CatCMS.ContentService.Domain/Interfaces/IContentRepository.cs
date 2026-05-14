using CatCMS.ContentService.Domain.Entities;

namespace CatCMS.ContentService.Domain.Interfaces
{
    public interface IContentRepository
    {
        Task<IEnumerable<Content>> GetAllAsync();
        Task<Content?> GetByIdAsync(Guid id);
        Task<Content> CreateAsync(Content content);
        Task<Content> UpdateAsync(Content content);
        Task DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
    }
}