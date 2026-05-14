using CatCMS.UserService.Application.DTOs;
using CatCMS.UserService.Domain.Entities;

namespace CatCMS.UserService.Application.Mappers;

public static class UserMapper
{
    public static UserResponseDto ToResponseDto(User user) => new()
    {
        Id = user.Id,
        FullName = user.FullName,
        Email = user.Email,
        Status = user.Status,
        CreatedDate = user.CreatedDate,
        UpdatedDate = user.UpdatedDate
    };
}