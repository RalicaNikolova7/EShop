using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

namespace TestProject2.Data.Models;

public class User
{
    [Key]
    public string Id { get; set; } = string.Empty;

    [Required]
    public string Username { get; set; } = string.Empty;
     
    [Required]
    [EmailAddress] 
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Avatar { get; set; } = string.Empty;

    public string Bio { get; set; } = string.Empty;
        
    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User()
    {
        Id = Guid.NewGuid().ToString();
        CreatedAt = DateTime.UtcNow;
    }
}