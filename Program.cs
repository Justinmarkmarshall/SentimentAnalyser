using SentimentAnalyser.Clients;

namespace SentimentAnalyser
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
                });


            //add XClient by dependency injection
            builder.Services.AddSingleton<IXClient, XClient>();
            // Add other services as needed
            builder.Services.AddSingleton<IRedditServer, RedditServer>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
