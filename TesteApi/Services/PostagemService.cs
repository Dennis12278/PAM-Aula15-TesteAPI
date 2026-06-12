
using System.Text.Json;
using TesteApi.Models;

namespace TesteApi.Services
{
    public class PostagemService
    {
        //url
        //htttp
        ///método
        /// response
        /// postagem
        /// JSON

        HttpClient client;
        List<Postagem> postagens;
        JsonSerializerOptions options;

        public PostagemService() { 
            client = new HttpClient();
            options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true

            };
        
        }

        public List<Postagem> getPostagens()
        {
            return postagens;
        }
            


    }
}
