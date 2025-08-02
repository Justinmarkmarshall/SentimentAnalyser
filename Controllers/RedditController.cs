using Microsoft.AspNetCore.Mvc;
using Reddit.Controllers;
using SentimentAnalyser.Clients;

namespace SentimentAnalyser.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RedditController : Controller
    {
        public IRedditServer _redditServer;

        public RedditController(IRedditServer redditServer)
        {
            _redditServer = redditServer;
        }


        [HttpPost]
        public async Task<ActionResult<List<string>>> Call(string company, int? number)
        {
            if (string.IsNullOrWhiteSpace(company))
                return BadRequest("Text cannot be empty.");

            if (number is null or <= 0)
                number = 2; // Default to 2 posts if not specified

            var result = await _redditServer.Chunk(company, postLimit: number.Value);
            return Ok(result);
        }
    }
}
