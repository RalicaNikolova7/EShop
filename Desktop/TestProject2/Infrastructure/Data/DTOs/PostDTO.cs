using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
public class PostDto
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;
    
    [JsonProperty("userId")]
    public string UserId { get; set; } = string.Empty;
    
    [JsonProperty("content")]
    public string Content { get; set; } = string.Empty;

    [JsonProperty("image")]
    public string? Image { get; set; } 

    [JsonProperty("createdAt")]
    public DateTime CreatedAt { get; set; } 
}
