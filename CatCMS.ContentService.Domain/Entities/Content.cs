using CatCMS.ContentService.Domain.Enums;

namespace CatCMS.ContentService.Domain.Entities
{
    public class Content
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Summary { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public ContentStatus Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
    }
}