using Microsoft.AspNetCore.Mvc;
using SentimentAnalyser.Shared;
using System.Diagnostics;
using System.Reflection.Emit;
using System.Text.Json;

namespace SentimentAnalyser.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SentimentController : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<SentimentResponse>> Analyze([FromBody] SentimentRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Text))
                return BadRequest("Text cannot be empty.");

            var result = await CallAnalyzePythonModel(request.Text);
            return Ok(result);
        }


        [HttpPost("batch")]
        public async Task<ActionResult<SentimentResponse>> AnalyzeBatch(List<string> requests)
        {
            if (requests == null || requests.Count == 0)
                return BadRequest("Requests cannot be empty.");
          
            var result = await CallAnalyzeThesePythonModel(requests);

            return Ok(result);
        }

        private async Task<SentimentResponse> CallAnalyzePythonModel(string text)
        {
            var errorMessage = "";

            try
            {
                var scriptPath = Path.Combine(AppContext.BaseDirectory, "AIModels", "CardiffNLP.py");
                var startInfo = new ProcessStartInfo
                {
                    FileName = "python3",
                    Arguments = $"\"{scriptPath}\" \"{text}\"",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(startInfo)!;
                
                string output = await process.StandardOutput.ReadToEndAsync();
                string errors = await process.StandardError.ReadToEndAsync();

                await process.WaitForExitAsync();

                if (string.IsNullOrWhiteSpace(output) && !string.IsNullOrEmpty(errors))
                {
                    errorMessage = $"Python error: {errors}";
                }

                else if (!string.IsNullOrEmpty(errors))
                {
                    Console.Write($"Python error: {errors}");
                }

                string sanitizedOutput = output.Trim();


                //var innerJson = JsonSerializer.Deserialize<string>(sanitizedOutput)!;
                var test = JsonSerializer.Deserialize<SentimentResponse>(sanitizedOutput, Utilities.options);

                return test;
            }
            catch (Exception ex)
            {
                return new SentimentResponse
                {
                    Label = string.IsNullOrEmpty(errorMessage) ? ex.Message : errorMessage,
                    Score = 0.0f
                };
            }
        }


        private async Task<SentimentResponse> CallAnalyzeThesePythonModel(List<string> posts)
        {
            var errorMessage = "";

            try
            {
                string pythonExe = "python3"; // or "python3"
                string scriptPath = Path.Combine(AppContext.BaseDirectory, "AIModels", "CardiffAnalyseThese.py");

                string inputJson = JsonSerializer.Serialize(posts);

                var psi = new ProcessStartInfo
                {
                    FileName = pythonExe,
                    Arguments = scriptPath,
                    RedirectStandardInput = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(psi);


                await process.StandardInput.WriteAsync(inputJson);
                process.StandardInput.Close();

                string output = await process.StandardOutput.ReadToEndAsync();
                string error = await process.StandardError.ReadToEndAsync();
                await process.WaitForExitAsync();


                var sentimentResult = JsonSerializer.Deserialize<SentimentResponse>(output, Utilities.options);
                return sentimentResult;
            }
            catch (Exception ex)
            {
                return new SentimentResponse
                {
                    Label = string.IsNullOrEmpty(errorMessage) ? ex.Message : errorMessage,
                    Score = 0.0f
                };
            }
        }

        public class SentimentResponse
        {
            private string _label = string.Empty;
            private float _score;

            public string Label
            {
                get => _label;
                set => _label = MapLabel(value);
            }

            public float Score
            {
                get => _score;
                set => _score = MathF.Round(value, 2);
            }

            // This is the label mapper
            private static string MapLabel(string label) => label switch
            {
                "LABEL_0" => "NEGATIVE",
                "LABEL_1" => "NEUTRAL",
                "LABEL_2" => "POSITIVE",
                _ => label // pass through unchanged if already human-readable
            };
        }

        public class SentimentRequest
        {
            public string Text { get; set; } = string.Empty;
        }

       
    }
}
