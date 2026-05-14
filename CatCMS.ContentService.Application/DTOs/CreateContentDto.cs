using System.ComponentModel.DataAnnotations;

namespace CatCMS.ContentService.Application.DTOs
{
    public class CreateContentDto
    {
        [Required]
        [MaxLength(250)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Summary { get; set; }

        [Required]
        public string Body { get; set; } = string.Empty;

        [Required]
        public Guid CreatedBy { get; set; }
    }
}