using System.ComponentModel.DataAnnotations;

namespace TestProject2.Data.Models;

    public class Post
    {
        [Key]
        public string Id { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string UserId { get; set; } = string.Empty;

        public string Content {get;set;} = string.Empty;

        public string Image {get;set;} = string.Empty;

        [Required]
        public DateTime CreatedAt {get; set;} 

        public Post()
        {
            Id = Guid.NewGuid().ToString();
            CreatedAt = DateTime.UtcNow;
        }
    }

