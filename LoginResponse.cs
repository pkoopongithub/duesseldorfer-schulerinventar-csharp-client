using Newtonsoft.Json;

namespace Duesk.Api.Models;

public class LoginResponse
{
    [JsonProperty("success")]
    public bool Success { get; set; }
    
    [JsonProperty("userID")]
    public string? UserId { get; set; }
    
    [JsonProperty("session")]
    public string? Session { get; set; }
    
    [JsonProperty("error")]
    public string? Error { get; set; }
} 
