using System;
using System.Collections.Concurrent;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace learn
{
    public class Player
    {
        private const string BaseUrl = "http://ffa-game7.diandian.info";
        protected static readonly HttpClient client = new ();
        public static ConcurrentDictionary<int,int> Counter = new ();
        
        public int Id { get; set; }
        public string Name { get; set; }
        public string Token { get; set; }
        public int Count { get; set; }
        
        
        public async Task Lunch()
        {
            while (Count++ < 3)
            {
                // GET 请求
                string responseBody = await client.GetStringAsync("https://github.com");
                Console.WriteLine($"{Id}, {responseBody.Length}");
                await Task.Delay(new Random().Next(500, 1000));
            
                // POST 请求（携带 JSON 数据）
                var jsonContent = new StringContent("{\"name\":\"morpheus\",\"job\":\"leader\"}", System.Text.Encoding.UTF8, "application/json");
                var response = await client.PostAsync("https://reqres.in", jsonContent);
        
                string result = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"{Id}, {result.Length}");
                await Task.Delay(new Random().Next(500, 1000));

                Counter.AddOrUpdate(Id, 1, static (_, value)=> value+1);
            }
        }

        protected async Task<TR?> Do<T,TR>(string url,T r)
        {
            try
            {
                var response = await client.PostAsJsonAsync(url, r);
                return await response.Content.ReadFromJsonAsync<TR>();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
    }
}