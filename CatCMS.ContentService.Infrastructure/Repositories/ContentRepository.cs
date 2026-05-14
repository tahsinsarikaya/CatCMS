using CatCMS.ContentService.Domain.Entities;
using CatCMS.ContentService.Domain.Enums;
using CatCMS.ContentService.Domain.Exceptions;
using CatCMS.ContentService.Domain.Interfaces;
using CatCMS.ContentService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CatCMS.ContentService.Infrastructure.Repositories
{
    public class ContentRepository : IContentRepository
    {
        private readonly ContentDbContext _context;

        public ContentRepository(ContentDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Content>> GetAllAsync()
        {
            return await _context.Contents
                .Where(c => c.Status != ContentStatus.Deleted)
                .ToListAsync();
        }

        public async Task<Content?> GetByIdAsync(Guid id)
        {
            return await _context.Contents.FirstOrDefaultAsync(c => c.Id == id && c.Status != ContentStatus.Deleted);
        }

        public async Task<Content> CreateAsync(Content content)
        {
            content.Id = Guid.NewGuid();
            content.CreatedDate = DateTime.UtcNow;
            content.Status = ContentStatus.Active;

            await _context.Contents.AddAsync(content);
            await _context.SaveChangesAsync();

            return content;
        }

        public async Task<Content> UpdateAsync(Content content)
        {
            content.UpdatedDate = DateTime.UtcNow;

            _context.Contents.Update(content);
            await _context.SaveChangesAsync();

            return content;
        }

        public async Task DeleteAsync(Guid id)
        {
            var content = await _context.Contents.FindAsync(id);

            if (content is null)
                throw new ContentNotFoundException(id);

            content.Status = ContentStatus.Deleted;
            content.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _context.Contents.AnyAsync(c => c.Id == id && c.Status != ContentStatus.Deleted);
        }
    }
}