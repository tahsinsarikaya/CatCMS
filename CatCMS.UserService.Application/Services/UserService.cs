using CatCMS.UserService.Application.DTOs;
using CatCMS.UserService.Application.Interfaces;
using CatCMS.UserService.Application.Mappers;
using CatCMS.UserService.Domain.Entities;
using CatCMS.UserService.Domain.Exceptions;
using CatCMS.UserService.Domain.Interfaces;

namespace CatCMS.UserService.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<IEnumerable<UserResponseDto>> GetAllAsync()
    {
        var users = await _userRepository.GetAllAsync();
        return users.Select(UserMapper.ToResponseDto);
    }

    public async Task<UserResponseDto?> GetByIdAsync(Guid id)
    {
        var user = await _userRepository.GetByIdAsync(id);

        if (user is null)
            throw new UserNotFoundException(id);

        return UserMapper.ToResponseDto(user);
    }

    public async Task<UserResponseDto> CreateAsync(CreateUserDto dto)
    {
        if (await _userRepository.ExistsByEmailAsync(dto.Email))
            throw new UserValidationException($"Email '{dto.Email}' is already in use.");

        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email
        };

        var createdUser = await _userRepository.CreateAsync(user);
        return UserMapper.ToResponseDto(createdUser);
    }

    public async Task<UserResponseDto> UpdateAsync(Guid id, UpdateUserDto dto)
    {
        var user = await _userRepository.GetByIdAsync(id);

        if (user is null)
            throw new UserNotFoundException(id);

        if (await _userRepository.ExistsByEmailAsync(dto.Email, id))
            throw new UserValidationException($"Email '{dto.Email}' is already in use.");

        user.FullName = dto.FullName;
        user.Email = dto.Email;

        var updatedUser = await _userRepository.UpdateAsync(user);
        return UserMapper.ToResponseDto(updatedUser);
    }

    public async Task DeleteAsync(Guid id)
    {
        var exists = await _userRepository.ExistsAsync(id);

        if (!exists)
            throw new UserNotFoundException(id);

        await _userRepository.DeleteAsync(id);
    }
}