using Server.Models;
using System.Net;
using System.Runtime.Caching;

namespace Server;

internal class Program
{
    static MemoryCache cache = MemoryCache.Default;

    static async Task Main(string[] args)
    {
        using var listener = new HttpListener();
        listener.Prefixes.Add("http://localhost:5000/");
        listener.Start();
        Console.WriteLine("Restaurant Server is running at http://localhost:5000/");
        using var db = new RestorantContext();
        while (true)
        {
            var context = await listener.GetContextAsync();
            var request = context.Request;
            var response = context.Response;
            if (!int.TryParse(request.QueryString["id"], out int id))
            {
                response.StatusCode = 400;
                await WriteResponse(response, "Error or missing 'id' parameter.");
                continue;
            }
            string data;
            if (cache.Contains(id.ToString()))
            {
                var food = cache.Get(id.ToString()) as Foods;
                data = $"Found in cache — {id}: {food!.Name} ({food.Category}) - {food.Price} Azn";
            }
            else
            {
                var food = await db.Foods.FindAsync(id);
                if (food != null)
                {
                    var policy = new CacheItemPolicy
                    {
                        AbsoluteExpiration = DateTimeOffset.Now.AddMinutes(10)
                    };
                    cache.Add(id.ToString(), food, policy);
                    data = $"Found in database — {id}: {food.Name} ({food.Category}) - {food.Price} Azn";
                }
                else
                {
                    data = $"Food with id = {id} not found.";
                }
            }
            await WriteResponse(response, data);
        }
    }
    private static async Task WriteResponse(HttpListenerResponse response, string text)
    {
        response.ContentType = "text/plain; charset=utf-8";
        using var writer = new StreamWriter(response.OutputStream);
        await writer.WriteAsync(text);
        await writer.FlushAsync();
        response.Close();
    }

}
