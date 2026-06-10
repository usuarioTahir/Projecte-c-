using System.Text.Json;
using GameVault.Models;

namespace GameVault.Services
{
    public class RawgResultado
    {
        public int id { get; set; }
        public string name { get; set; } = "";
        public string background_image { get; set; } = "";
        public double rating { get; set; }
        public List<RawgPlataforma> platforms { get; set; } = new();
    }

    public class RawgPlataforma
    {
        public RawgPlataformaInfo platform { get; set; } = new();
    }

    public class RawgPlataformaInfo
    {
        public string name { get; set; } = "";
    }

    public class RawgService
    {
        private readonly HttpClient _http;
        private const string ApiKey = "7b3e9a15682843a68fc905687858b143";
        private const string BaseUrl = "https://api.rawg.io/api";

        public RawgService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient();
        }

        public async Task<List<RawgResultado>> BuscarJuegos(string query)
        {
            var url = $"{BaseUrl}/games?key={ApiKey}&search={Uri.EscapeDataString(query)}&page_size=10";
            var response = await _http.GetStringAsync(url);

            using var doc = JsonDocument.Parse(response);
            var results = doc.RootElement.GetProperty("results");

            var lista = new List<RawgResultado>();
            foreach (var item in results.EnumerateArray())
            {
                var r = new RawgResultado
                {
                    id = item.GetProperty("id").GetInt32(),
                    name = item.GetProperty("name").GetString() ?? "",
                    background_image = item.TryGetProperty("background_image", out var img) ? img.GetString() ?? "" : "",
                    rating = item.GetProperty("rating").GetDouble()
                };

                if (item.TryGetProperty("platforms", out var plats) && plats.ValueKind != JsonValueKind.Null)
                {
                    foreach (var p in plats.EnumerateArray())
                    {
                        r.platforms.Add(new RawgPlataforma
                        {
                            platform = new RawgPlataformaInfo
                            {
                                name = p.GetProperty("platform").GetProperty("name").GetString() ?? ""
                            }
                        });
                    }
                }

                lista.Add(r);
            }

            return lista;
        }
    }
}