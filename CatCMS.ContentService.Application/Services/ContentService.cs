using CatCMS.ContentService.Application.DTOs;
using CatCMS.ContentService.Application.Interfaces;
using CatCMS.ContentService.Application.Mappers;
using CatCMS.ContentService.Domain.Entities;
using CatCMS.ContentService.Domain.Exceptions;
using CatCMS.ContentService.Domain.Interfaces;

namespace CatCMS.ContentService.Application.Services
{
    public class ContentService : IContentService
    {
        private readonly IContentRepository _contentRepository;
        private readonly IUserValidationService _userValidationService;

        public ContentService(IContentRepository contentRepository, IUserValidationService userValidationService)
        {
            _contentRepository = contentRepository;
            _userValidationService = userValidationService;
        }

        public async Task<IEnumerable<ContentResponseDto>> GetAllAsync()
        {
            var contents = await _contentRepository.GetAllAsync();
            return contents.Select(ContentMapper.ToResponseDto);
        }

        public async Task<ContentResponseDto?> GetByIdAsync(Guid id)
        {
            var content = await _contentRepository.GetByIdAsync(id);

            if (content is null)
                throw new ContentNotFoundException(id);

            return ContentMapper.ToResponseDto(content);
        }

        public async Task<ContentResponseDto> CreateAsync(CreateContentDto dto)
        {
            var userExists = await _userValidationService.UserExistsAsync(dto.CreatedBy);

            if (!userExists)
                throw new ContentValidationException($"User with id '{dto.CreatedBy}' was not found.");

            var content = new Content
            {
                Title = dto.Title,
                Summary = dto.Summary,
                Body = dto.Body,
                CreatedBy = dto.CreatedBy
            };

            var created = await _contentRepository.CreateAsync(content);
            return ContentMapper.ToResponseDto(created);
        }

        public async Task<ContentResponseDto> UpdateAsync(Guid id, UpdateContentDto dto)
        {
            var content = await _contentRepository.GetByIdAsync(id);

            if (content is null)
                throw new ContentNotFoundException(id);

            var userExists = await _userValidationService.UserExistsAsync(dto.UpdatedBy);

            if (!userExists)
                throw new ContentValidationException($"User with id '{dto.UpdatedBy}' was not found.");

            content.Title = dto.Title;
            content.Summary = dto.Summary;
            content.Body = dto.Body;
            content.UpdatedBy = dto.UpdatedBy;

            var updated = await _contentRepository.UpdateAsync(content);
            return ContentMapper.ToResponseDto(updated);
        }

        public async Task DeleteAsync(Guid id)
        {
            var exists = await _contentRepository.ExistsAsync(id);

            if (!exists)
                throw new ContentNotFoundException(id);

            await _contentRepository.DeleteAsync(id);
        }
    }
}