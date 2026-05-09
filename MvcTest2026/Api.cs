using System.Text.Json;

namespace MvcTest2026
{
    using Models;
    public class Api
    {
        private string url = "https://csharp.janjanousek.cz/api/dic/";

        public async Task<Json> ValidateDic(string dic) {
            using (HttpClient cl = new HttpClient()) {

                Dictionary<string, string> k = new Dictionary<string, string>{
                    {"dic",dic }
                };
                

                cl.DefaultRequestHeaders.Add("X-AppName", "vsb");
                var content = new FormUrlEncodedContent(k);
                HttpResponseMessage res = await cl.PostAsync(url,content);

                if ((int)res.StatusCode == 500 || (int)res.StatusCode == 429) { 
                    Task.Delay(8000).Wait();
                    res = await cl.PostAsync(url, content);
                }
                if (res.IsSuccessStatusCode) {
                    string json = await res.Content.ReadAsStringAsync();
                    Console.WriteLine(json);
                    
                    return JsonSerializer.Deserialize<Json>(json);
                }
                Console.WriteLine((int)res.StatusCode);
                Console.WriteLine("Chiba");
                return null;
            }
        }

    }
}
