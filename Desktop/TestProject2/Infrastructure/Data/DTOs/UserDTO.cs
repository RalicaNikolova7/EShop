using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
public class UserDto
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("username")]
    public string Username { get; set; } = string.Empty;

    [JsonProperty("email")]
    public string Email { get; set; } = string.Empty;

    [JsonProperty("avatar")]
    public string Avatar { get; set; } = string.Empty;
    
    [JsonProperty("bio")]    
    public string Bio { get; set; } = string.Empty;

    [JsonProperty("createdAt")]    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
