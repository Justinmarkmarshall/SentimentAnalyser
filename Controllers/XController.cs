using Microsoft.AspNetCore.Mvc;
using SentimentAnalyser.Clients;
using System.Diagnostics;
using System.Text.Json;

namespace SentimentAnalyser.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class XController : ControllerBase
    {
        public IXClient _xClient { get; }

        public XController(IXClient xClient)
        {
            _xClient = xClient;
        }

        [HttpPost]
        public async Task<ActionResult<Tweets>> Call(string company)
        {
            if (string.IsNullOrWhiteSpace(company))
                return BadRequest("Text cannot be empty.");

            var result = await _xClient.GetXDataForCompany(company);
            return Ok(result);
        }

        public class Tweets
        {
            public List<string> tweets { get; set; } = new List<string>();
        }
    }
}
