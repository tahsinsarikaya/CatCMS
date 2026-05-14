using CatCMS.ContentService.Application.DTOs;
using CatCMS.ContentService.Domain.Entities;

namespace CatCMS.ContentService.Application.Mappers
{
    public static class ContentMapper
    {
        public static ContentResponseDto ToResponseDto(Content content)
        {
            return new ContentResponseDto
            {
                Id = content.Id,
                Title = content.Title,
                Summary = content.Summary,
                Body = content.Body,
                Status = content.Status,
                CreatedDate = content.CreatedDate,
                UpdatedDate = content.UpdatedDate,
                CreatedBy = content.CreatedBy,
                UpdatedBy = content.UpdatedBy
            };
        }
    }
}