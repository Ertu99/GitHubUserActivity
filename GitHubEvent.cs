using System.Text.Json.Serialization;

namespace GitHubUserActivity;

public class GitHubEvent
{
    [JsonPropertyName("type")]
    public string Type { get; set; }
    
    [JsonPropertyName("repo")]
    public GitHubRepo Repo { get; set; }
}

public class GitHubRepo
{
    [JsonPropertyName("name")]
    public string Name { get; set; }
}