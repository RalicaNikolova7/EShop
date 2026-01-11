using System.Collections.Generic;
using System.Linq;
using EShop.Data.Models;
using EShop.DTOs;

namespace EShop.Services
{
    public class UserService
    {
        private readonly List<User> users = new();

        public void AddUser(User user)
        {
            users.Add(user);
        }

        public List<UserDto> GetAllUsers()
        {
            return users.Select(u => new UserDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email
            }).ToList();
        }

        public bool DeleteUser(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);
            if (user == null) return false;
            users.Remove(user);
            return true;
        }
    }
}
