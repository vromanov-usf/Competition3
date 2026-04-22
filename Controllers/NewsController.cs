using System.Text.Json;
using BusinessNewsApp.Models;
using Microsoft.AspNetCore.Mvc;
using BusinessNewsApp.Models;

namespace BusinessNewsApp.Controllers
{
    public class NewsController : Controller
    {
        private readonly IConfiguration _configuration;

        public NewsController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<IActionResult> Index()
        {
            string apiKey = _configuration["NewsApi:ApiKey"];

            string url = $"https://newsapi.org/v2/top-headlines?country=us&category=business&apiKey={apiKey}";

            using HttpClient client = new HttpClient();
            string response = await client.GetStringAsync(url);

            using JsonDocument doc = JsonDocument.Parse(response);

            List<NewsArticle> articles = new List<NewsArticle>();

            foreach (JsonElement item in doc.RootElement.GetProperty("articles").EnumerateArray())
            {
                string sourceName = "";
                string title = "";
                string articleUrl = "";

                if (item.TryGetProperty("source", out JsonElement source) &&
                    source.TryGetProperty("name", out JsonElement sourceNameElement))
                {
                    sourceName = sourceNameElement.GetString();
                }

                if (item.TryGetProperty("title", out JsonElement titleElement))
                {
                    title = titleElement.GetString();
                }

                if (item.TryGetProperty("url", out JsonElement urlElement))
                {
                    articleUrl = urlElement.GetString();
                }

                articles.Add(new NewsArticle
                {
                    SourceName = sourceName,
                    Title = title,
                    Url = articleUrl
                });
            }

            return View(articles);
        }
    }
}