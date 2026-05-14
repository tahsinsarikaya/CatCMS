using CatCMS.ContentService.Application.DTOs;

namespace CatCMS.ContentService.Application.Interfaces
{
    public interface IContentService
    {
        Task<IEnumerable<ContentResponseDto>> GetAllAsync();
        Task<ContentResponseDto?> GetByIdAsync(Guid id);
        Task<ContentResponseDto> CreateAsync(CreateContentDto dto);
        Task<ContentResponseDto> UpdateAsync(Guid id, UpdateContentDto dto);
        Task DeleteAsync(Guid id);
    }
}