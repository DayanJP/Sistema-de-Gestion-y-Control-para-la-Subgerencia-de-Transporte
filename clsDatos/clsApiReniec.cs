using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace clsDatos
{
    public class clsApiReniec
    {
        private readonly string token = "eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9.eyJlbWFpbCI6ImRqMjAyMjA3NTc0OUB2aXJ0dWFsLnVwdC5wZSJ9.fGTQruDqjUuJxwFwfE1l10WsE6Pj3qVx9p1aYTB6fh4\r\n\r\n";

        public async Task<(string nombres, string apellidoPaterno, string apellidoMaterno)> BuscarPorDNI(string dni)
        {
            string url = $"https://dniruc.apisperu.com/api/v1/dni/{dni}?token={token}";

            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    JObject data = JObject.Parse(json);

                    return (
                        data["nombres"]?.ToString() ?? "",
                        data["apellidoPaterno"]?.ToString() ?? "",
                        data["apellidoMaterno"]?.ToString() ?? ""
                    );
                }
                else
                {
                    return (null, null, null);
                }
            }
        }
    }
}
