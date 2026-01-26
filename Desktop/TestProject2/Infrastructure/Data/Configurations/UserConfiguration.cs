using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestProject2.Data.Models;

namespace TestProject2.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    private const string JsonPath = "../Infrastructure/jsons/users.json";
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<User> builder)
    {
        builder.HasData(SeedUsers());
    }

    private List<User> SeedUsers()
    {
        List<User> result = new();
        List<UserDto> userDtos = ReadJSONUsers();

        foreach(UserDto UserDto in userDtos)
        {
            User user = CastDTOToUser(UserDto);
            result.Add(user);
        }
        return result;
    }

private List<UserDto> ReadJSONUsers()
{
    string text = File.ReadAllText(JsonPath);
    List<UserDto>? users = JsonSerializer.Deserialize<List<UserDto>>(text);

    if(users == null || users.Count == 0)
    {
        throw new Exception("Could not read user json file.");
    }

    return users;
}

    private User CastDTOToUser(UserDto userDTO) 
    {
        return new User
        {
            Id = userDTO.Id,
            Username = userDTO.Username,
            Email = userDTO.Email,
            Avatar = userDTO.Avatar,
            Bio = userDTO.Bio,
            CreatedAt = userDTO.CreatedAt

        };
   }
}