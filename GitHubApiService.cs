using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Schema;

namespace GitHubUserActivity;

public class GitHubApiService
{
    public async Task<List<GitHubEvent>> GetUserActivity(string username)
    {
        string url = $"https://api.github.com/users/{username}/events";

        using var client = new HttpClient();
        
        client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("GitHubUserActivityApp", "1.0"));

        try
        {
            var response = await client.GetAsync(url);

            response.EnsureSuccessStatusCode();

            var stream = await response.Content.ReadAsStreamAsync();

            var events = await JsonSerializer.DeserializeAsync<List<GitHubEvent>>(stream);

            return events ?? new List<GitHubEvent>();

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Hata: {ex.Message}");
            return new List<GitHubEvent>();
        }
    }
    }
