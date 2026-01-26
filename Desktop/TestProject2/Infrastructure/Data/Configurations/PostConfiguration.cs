using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestProject2.Data.Models;

namespace Infrastructure.Data.Configurations
{
public class PostConfiguration : IEntityTypeConfiguration<Post>
{
    private const string JsonPath = "../Infrastructure/jsons/posts.json";
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Post> builder)
    {
        builder.HasData(SeedPosts());
    }

    private List<Post> SeedPosts()
    {
        List<Post> result = new();
        List<PostDto> postDtos = ReadJSONPosts();

        foreach(PostDto PostDto in postDtos)
        {
            Post post = CastDTOToPost(PostDto);
            result.Add(post);
        }
        return result;
    }

private List<PostDto> ReadJSONPosts()
{
    string text = File.ReadAllText(JsonPath);
    List<PostDto>? posts = JsonSerializer.Deserialize<List<PostDto>>(text);

    if(posts == null || posts.Count == 0)
    {
        throw new Exception("Could not read post json file.");
    }

    return posts;
}

    private Post CastDTOToPost(PostDto postDTO) 
    {
        return new Post
        {
            Id = postDTO.Id,
            UserId = postDTO.UserId,
            Content = postDTO.Content,
            Image = postDTO.Image,
            CreatedAt = postDTO.CreatedAt,

        };
   }
}
}