using CatCMS.UserService.Application.DTOs;
using CatCMS.UserService.Application.Mappers;
using AppServices = CatCMS.UserService.Application.Services;
using CatCMS.UserService.Domain.Entities;
using CatCMS.UserService.Domain.Enums;
using CatCMS.UserService.Domain.Exceptions;
using CatCMS.UserService.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace CatCMS.UserService.Tests.Services
{
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> _mockRepository;
        private readonly AppServices.UserService _userService;

        public UserServiceTests()
        {
            _mockRepository = new Mock<IUserRepository>();
            _userService = new AppServices.UserService(_mockRepository.Object);
        }

        // GetAllAsync
        [Fact]
        public async Task GetAllAsync_ShouldReturnAllUsers()
        {
            // Arrange
            var users = new List<User>
            {
                new User { Id = Guid.NewGuid(), FullName = "John Doe", Email = "john@example.com", Status = UserStatus.Active, CreatedDate = DateTime.UtcNow },
                new User { Id = Guid.NewGuid(), FullName = "Jane Doe", Email = "jane@example.com", Status = UserStatus.Active, CreatedDate = DateTime.UtcNow }
            };
            _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(users);

            // Act
            var result = await _userService.GetAllAsync();

            // Assert
            result.Should().HaveCount(2);
        }

        // GetByIdAsync
        [Fact]
        public async Task GetByIdAsync_WhenUserExists_ShouldReturnUser()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User { Id = userId, FullName = "John Doe", Email = "john@example.com", Status = UserStatus.Active, CreatedDate = DateTime.UtcNow };
            _mockRepository.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);

            // Act
            var result = await _userService.GetByIdAsync(userId);

            // Assert
            result.Should().NotBeNull();
            result!.Id.Should().Be(userId);
            result.FullName.Should().Be("John Doe");
        }

        [Fact]
        public async Task GetByIdAsync_WhenUserNotExists_ShouldThrowUserNotFoundException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            _mockRepository.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync((User?)null);

            // Act
            var act = async () => await _userService.GetByIdAsync(userId);

            // Assert
            await act.Should().ThrowAsync<UserNotFoundException>();
        }

        // CreateAsync
        [Fact]
        public async Task CreateAsync_WhenEmailIsUnique_ShouldCreateUser()
        {
            // Arrange
            var dto = new CreateUserDto { FullName = "John Doe", Email = "john@example.com" };
            var createdUser = new User { Id = Guid.NewGuid(), FullName = dto.FullName, Email = dto.Email, Status = UserStatus.Active, CreatedDate = DateTime.UtcNow };

            _mockRepository.Setup(r => r.ExistsByEmailAsync(dto.Email, null)).ReturnsAsync(false);
            _mockRepository.Setup(r => r.CreateAsync(It.IsAny<User>())).ReturnsAsync(createdUser);

            // Act
            var result = await _userService.CreateAsync(dto);

            // Assert
            result.Should().NotBeNull();
            result.Email.Should().Be(dto.Email);
            result.FullName.Should().Be(dto.FullName);
        }

        [Fact]
        public async Task CreateAsync_WhenEmailAlreadyExists_ShouldThrowUserValidationException()
        {
            // Arrange
            var dto = new CreateUserDto { FullName = "John Doe", Email = "john@example.com" };
            _mockRepository.Setup(r => r.ExistsByEmailAsync(dto.Email, null)).ReturnsAsync(true);

            // Act
            var act = async () => await _userService.CreateAsync(dto);

            // Assert
            await act.Should().ThrowAsync<UserValidationException>();
        }

        // UpdateAsync
        [Fact]
        public async Task UpdateAsync_WhenUserExistsAndEmailIsUnique_ShouldUpdateUser()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var dto = new UpdateUserDto { FullName = "John Updated", Email = "johnupdated@example.com" };
            var existingUser = new User { Id = userId, FullName = "John Doe", Email = "john@example.com", Status = UserStatus.Active, CreatedDate = DateTime.UtcNow };
            var updatedUser = new User { Id = userId, FullName = dto.FullName, Email = dto.Email, Status = UserStatus.Active, CreatedDate = DateTime.UtcNow, UpdatedDate = DateTime.UtcNow };

            _mockRepository.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(existingUser);
            _mockRepository.Setup(r => r.ExistsByEmailAsync(dto.Email, userId)).ReturnsAsync(false);
            _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<User>())).ReturnsAsync(updatedUser);

            // Act
            var result = await _userService.UpdateAsync(userId, dto);

            // Assert
            result.Should().NotBeNull();
            result.FullName.Should().Be("John Updated");
            result.Email.Should().Be("johnupdated@example.com");
        }

        [Fact]
        public async Task UpdateAsync_WhenUserNotExists_ShouldThrowUserNotFoundException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var dto = new UpdateUserDto { FullName = "John Updated", Email = "johnupdated@example.com" };
            _mockRepository.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync((User?)null);

            // Act
            var act = async () => await _userService.UpdateAsync(userId, dto);

            // Assert
            await act.Should().ThrowAsync<UserNotFoundException>();
        }

        // DeleteAsync
        [Fact]
        public async Task DeleteAsync_WhenUserExists_ShouldDelete()
        {
            // Arrange
            var userId = Guid.NewGuid();
            _mockRepository.Setup(r => r.ExistsAsync(userId)).ReturnsAsync(true);
            _mockRepository.Setup(r => r.DeleteAsync(userId)).Returns(Task.CompletedTask);

            // Act
            var act = async () => await _userService.DeleteAsync(userId);

            // Assert
            await act.Should().NotThrowAsync();
        }

        [Fact]
        public async Task DeleteAsync_WhenUserNotExists_ShouldThrowUserNotFoundException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            _mockRepository.Setup(r => r.ExistsAsync(userId)).ReturnsAsync(false);

            // Act
            var act = async () => await _userService.DeleteAsync(userId);

            // Assert
            await act.Should().ThrowAsync<UserNotFoundException>();
        }
    }
}