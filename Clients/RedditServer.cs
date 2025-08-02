using Reddit;
using Reddit.Controllers;
using SentimentAnalyser.Mappers;
using SentimentAnalyser.Model;
using SentimentAnalyser.Shared;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text.Json;

namespace SentimentAnalyser.Clients
{
    public class RedditServer : IRedditServer
    {
        private readonly RedditClient _redditClient;
        private readonly IConfiguration _config;

        private readonly HttpClient _httpClient;

        public RedditServer(IConfiguration config)
        {
            _config = config;
            var clientId = _config["Reddit:ClientId"];
            var clientSecret = _config["Reddit:ClientSecret"];
            var userName = _config["Reddit:Username"];
            var refreshToken = _config["Reddit:AccessToken"];

            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://oauth.reddit.com/")
            };

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", refreshToken);
            _httpClient.DefaultRequestHeaders.Add("User-Agent", userName);
        }

        public async Task<List<string>> Chunk(string company, int postLimit = 2)
        {
            try
            {
                var url = $"search?q={Uri.EscapeDataString(company)}&sort=new&limit={postLimit}";

                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var redditListing = JsonSerializer.Deserialize<RedditListing>(json, Utilities.options);

                return redditListing!.Map();
            }
            catch (Exception ex)
            {
                if (ex.Source == "Newtonsoft.Json")
                {
                    Console.WriteLine($"Probably need to update your refresh token.");
                }
                
                return new List<string>();
            }  
        }
    }

    public interface IRedditServer
    {
        public Task<List<string>> Chunk(string company, int postLimit = 2);
    }
}
