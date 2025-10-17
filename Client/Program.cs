using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Client
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            using var client = new HttpClient();

            Console.Write("Enter food id: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Wrong id!!!");
                return;
            }

            try
            {
                var response = await client.GetAsync($"http://localhost:5000/?id={id}");
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                Console.WriteLine(content);
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"error: {ex.Message}");
            }
        }
    }
}
