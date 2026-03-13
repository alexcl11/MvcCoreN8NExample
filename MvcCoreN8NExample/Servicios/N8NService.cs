using MvcCoreN8NExample.Models;
using Newtonsoft.Json;

namespace MvcCoreN8NExample.Servicios
{
    public class N8NService
    {
        public async Task<Response> Execute(string web)
        {
            string urlHost = "http://localhost:5678/";
            string request = "webhook-test/probando";
            using (HttpClient client = new HttpClient())
            {
                Data data = new Data
                {
                    PaginaWeb = web
                };
                client.BaseAddress = new Uri(urlHost);
                var response = await client.PostAsJsonAsync(request, data);
                // EXTREAMOS LOS DATOS DE LA RESPUESTA MAPEANDO
                // CON LA CLASE RESPONSE CON LOS TAGS JsonProperty
                Response datos = await response.Content.ReadAsAsync<Response>();
                return datos;
            }
        }
    }
}
