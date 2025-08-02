using System.Net.Http;
using System.Text.Json.Serialization;
using System.Text.Json;
using Tweetinvi;
using Tweetinvi.Models.V2;
using static SentimentAnalyser.Clients.XClient;

namespace SentimentAnalyser.Clients
{
    public class XClient : IXClient
    {
        private readonly TwitterClient _httpClient;
        private readonly IConfiguration _config;

        public XClient(IConfiguration config)
        {
            _config = config;

            var apiKey = _config["X:ApiKey"];
            var apiSecret = _config["X:ApiKeySecret"];
            var accessToken = _config["X:AccessToken"];
            var accessTokenSecret = _config["X:AccessTokenSecret"];

            _httpClient = new TwitterClient(apiKey, apiSecret, accessToken, accessTokenSecret);
        }

        /// <summary>
        /// Brings back 100 but can only be called once per month -- allowance resets on 15th August.
        /// </summary>
        /// <param name="company"></param>
        /// <returns></returns>
        public async Task<XTweets> GetXDataForCompany(string company)
        {
            var tweets = await _httpClient.SearchV2.SearchTweetsAsync(company);

            foreach (var tweet in tweets.Tweets)
            {
                tweet.Text = tweet.Text.Replace("\n", " ");
            }
            var response = new XTweets
            {
                Tweets = tweets.Tweets.ToList(),
            };

            return response;
        }

        public class XTweets
        {
            [JsonPropertyName("tweets")]
            public List<TweetV2> Tweets { get; set; } = new List<TweetV2>();

        }
    }

    public interface IXClient
    {
        public Task<XTweets> GetXDataForCompany(string company);
    }
}
