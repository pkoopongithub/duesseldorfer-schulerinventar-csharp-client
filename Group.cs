using Newtonsoft.Json;

namespace Duesk.Api.Models;

public class Group
{
    [JsonProperty("gruppeID")]
    public int GroupId { get; set; }
    
    [JsonProperty("name")]
    public string? Name { get; set; }
} 
