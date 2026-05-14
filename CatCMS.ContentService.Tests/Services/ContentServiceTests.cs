using CatCMS.ContentService.Application.DTOs;
using CatCMS.ContentService.Application.Interfaces;
using CatCMS.ContentService.Domain.Entities;
using CatCMS.ContentService.Domain.Enums;
using CatCMS.ContentService.Domain.Exceptions;
using CatCMS.ContentService.Domain.Interfaces;
using FluentAssertions;
using Moq;
using AppServices = CatCMS.ContentService.Application.Services;

namespace CatCMS.ContentService.Tests.Services
{
    public class ContentServiceTests
    {
        private readonly Mock<IContentRepository> _mockRepository;
        private readonly Mock<IUserValidationService> _mockUserValidationService;
        private readonly AppServices.ContentService _contentService;

        public ContentServiceTests()
        {
            _mockRepository = new Mock<IContentRepository>();
            _mockUserValidationService = new Mock<IUserValidationService>();
            _contentService = new AppServices.ContentService(
                _mockRepository.Object,
                _mockUserValidationService.Object);
        }

        // GetAllAsync
        [Fact]
        public async Task GetAllAsync_ShouldReturnAllContents()
        {
            // Arrange
            var contents = new List<Content>
            {
                new Content { Id = Guid.NewGuid(), Title = "Title 1", Body = "Body 1", Status = ContentStatus.Active, CreatedDate = DateTime.UtcNow, CreatedBy = Guid.NewGuid() },
                new Content { Id = Guid.NewGuid(), Title = "Title 2", Body = "Body 2", Status = ContentStatus.Active, CreatedDate = DateTime.UtcNow, CreatedBy = Guid.NewGuid() }
            };
            _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(contents);

            // Act
            var result = await _contentService.GetAllAsync();

            // Assert
            result.Should().HaveCount(2);
        }

        // GetByIdAsync
        [Fact]
        public async Task GetByIdAsync_WhenContentExists_ShouldReturnContent()
        {
            // Arrange
            var contentId = Guid.NewGuid();
            var content = new Content { Id = contentId, Title = "Title 1", Body = "Body 1", Status = ContentStatus.Active, CreatedDate = DateTime.UtcNow, CreatedBy = Guid.NewGuid() };
            _mockRepository.Setup(r => r.GetByIdAsync(contentId)).ReturnsAsync(content);

            // Act
            var result = await _contentService.GetByIdAsync(contentId);

            // Assert
            result.Should().NotBeNull();
            result!.Id.Should().Be(contentId);
            result.Title.Should().Be("Title 1");
        }

        [Fact]
        public async Task GetByIdAsync_WhenContentNotExists_ShouldThrowContentNotFoundException()
        {
            // Arrange
            var contentId = Guid.NewGuid();
            _mockRepository.Setup(r => r.GetByIdAsync(contentId)).ReturnsAsync((Content?)null);

            // Act
            var act = async () => await _contentService.GetByIdAsync(contentId);

            // Assert
            await act.Should().ThrowAsync<ContentNotFoundException>();
        }

        // CreateAsync
        [Fact]
        public async Task CreateAsync_WhenUserExists_ShouldCreateContent()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var dto = new CreateContentDto { Title = "Title 1", Body = "Body 1", CreatedBy = userId };
            var createdContent = new Content { Id = Guid.NewGuid(), Title = dto.Title, Body = dto.Body, Status = ContentStatus.Active, CreatedDate = DateTime.UtcNow, CreatedBy = userId };

            _mockUserValidationService.Setup(s => s.UserExistsAsync(userId)).ReturnsAsync(true);
            _mockRepository.Setup(r => r.CreateAsync(It.IsAny<Content>())).ReturnsAsync(createdContent);

            // Act
            var result = await _contentService.CreateAsync(dto);

            // Assert
            result.Should().NotBeNull();
            result.Title.Should().Be(dto.Title);
            result.CreatedBy.Should().Be(userId);
        }

        [Fact]
        public async Task CreateAsync_WhenUserNotExists_ShouldThrowContentValidationException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var dto = new CreateContentDto { Title = "Title 1", Body = "Body 1", CreatedBy = userId };
            _mockUserValidationService.Setup(s => s.UserExistsAsync(userId)).ReturnsAsync(false);

            // Act
            var act = async () => await _contentService.CreateAsync(dto);

            // Assert
            await act.Should().ThrowAsync<ContentValidationException>();
        }

        // UpdateAsync
        [Fact]
        public async Task UpdateAsync_WhenContentExistsAndUserExists_ShouldUpdateContent()
        {
            // Arrange
            var contentId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var dto = new UpdateContentDto { Title = "Updated Title", Body = "Updated Body", UpdatedBy = userId };
            var existingContent = new Content { Id = contentId, Title = "Title 1", Body = "Body 1", Status = ContentStatus.Active, CreatedDate = DateTime.UtcNow, CreatedBy = userId };
            var updatedContent = new Content { Id = contentId, Title = dto.Title, Body = dto.Body, Status = ContentStatus.Active, CreatedDate = DateTime.UtcNow, UpdatedDate = DateTime.UtcNow, CreatedBy = userId, UpdatedBy = userId };

            _mockRepository.Setup(r => r.GetByIdAsync(contentId)).ReturnsAsync(existingContent);
            _mockUserValidationService.Setup(s => s.UserExistsAsync(userId)).ReturnsAsync(true);
            _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<Content>())).ReturnsAsync(updatedContent);

            // Act
            var result = await _contentService.UpdateAsync(contentId, dto);

            // Assert
            result.Should().NotBeNull();
            result.Title.Should().Be("Updated Title");
            result.UpdatedBy.Should().Be(userId);
        }

        [Fact]
        public async Task UpdateAsync_WhenContentNotExists_ShouldThrowContentNotFoundException()
        {
            // Arrange
            var contentId = Guid.NewGuid();
            var dto = new UpdateContentDto { Title = "Updated Title", Body = "Updated Body", UpdatedBy = Guid.NewGuid() };
            _mockRepository.Setup(r => r.GetByIdAsync(contentId)).ReturnsAsync((Content?)null);

            // Act
            var act = async () => await _contentService.UpdateAsync(contentId, dto);

            // Assert
            await act.Should().ThrowAsync<ContentNotFoundException>();
        }

        [Fact]
        public async Task UpdateAsync_WhenUserNotExists_ShouldThrowContentValidationException()
        {
            // Arrange
            var contentId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var dto = new UpdateContentDto { Title = "Updated Title", Body = "Updated Body", UpdatedBy = userId };
            var existingContent = new Content { Id = contentId, Title = "Title 1", Body = "Body 1", Status = ContentStatus.Active, CreatedDate = DateTime.UtcNow, CreatedBy = Guid.NewGuid() };

            _mockRepository.Setup(r => r.GetByIdAsync(contentId)).ReturnsAsync(existingContent);
            _mockUserValidationService.Setup(s => s.UserExistsAsync(userId)).ReturnsAsync(false);

            // Act
            var act = async () => await _contentService.UpdateAsync(contentId, dto);

            // Assert
            await act.Should().ThrowAsync<ContentValidationException>();
        }

        // DeleteAsync
        [Fact]
        public async Task DeleteAsync_WhenContentExists_ShouldDelete()
        {
            // Arrange
            var contentId = Guid.NewGuid();
            _mockRepository.Setup(r => r.ExistsAsync(contentId)).ReturnsAsync(true);
            _mockRepository.Setup(r => r.DeleteAsync(contentId)).Returns(Task.CompletedTask);

            // Act
            var act = async () => await _contentService.DeleteAsync(contentId);

            // Assert
            await act.Should().NotThrowAsync();
        }

        [Fact]
        public async Task DeleteAsync_WhenContentNotExists_ShouldThrowContentNotFoundException()
        {
            // Arrange
            var contentId = Guid.NewGuid();
            _mockRepository.Setup(r => r.ExistsAsync(contentId)).ReturnsAsync(false);

            // Act
            var act = async () => await _contentService.DeleteAsync(contentId);

            // Assert
            await act.Should().ThrowAsync<ContentNotFoundException>();
        }
    }
}