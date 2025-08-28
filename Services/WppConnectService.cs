using DalSoft.RestClient;
using Microsoft.Extensions.Configuration;
using PokemonBot_sample.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PokemonBot_sample.Services
{
    public class WppConnectService
    {
        private readonly dynamic _client;
        private readonly string _hostUrl;

        public WppConnectService(IConfiguration configuration)
        {
            var wppConfig = configuration.GetSection("WppConnect");
            _hostUrl = wppConfig["HostUrl"];
            var url = wppConfig["Url"];
            var session = wppConfig["Session"];
            var token = wppConfig["Token"];

            _client = new RestClient($"{url}/{session}",
                new Dictionary<string, string> { { "authorization", $"Bearer {token}" } });
        }

        public async Task<dynamic> StartSession()
        {
            return await _client.Resource("start-session").Post(new { webhook = _hostUrl });
        }

        public async Task<dynamic> SendMessage(string phone, string message)
        {
            object post = new { message, phone, isGroup = phone.Contains("@g.us") };
            return await _client.Resource("send-message").Post(post);
        }

        public async Task<dynamic> SendPokemon(string phone, Pokemon pokemon, string caption)
        {
            object post = new { phone, path = pokemon.ImageUrl, caption, isGroup = phone.Contains("@g.us") };
            return await _client.Resource("send-image").Post(post);
        }

        public async Task<dynamic> SendFileUrl(string phone, string message, string filename, string url)
        {
            object post = new { message, phone, filename, url, isGroup = phone.Contains("@g.us") };
            return await _client.Resource("send-file").Post(post);
        }

        public async Task<dynamic> SendFile(string phone, string caption, string path)
        {
            var fileBytes = await System.IO.File.ReadAllBytesAsync(path);
            var fileBase64 = Convert.ToBase64String(fileBytes);
            var filename = Path.GetFileName(path);
            object post = new { phone, base64 = $"data:image/png;base64,{fileBase64}", filename, caption, isGroup = phone.Contains("@g.us") };
            return await _client.Resource("send-file-base64").Post(post);
        }

        public async Task<dynamic> JoinGroup(string inviteLink)
        {
            return await _client.Resource("join-group").Post(new { inviteLink });
        }

        public async Task<dynamic> LeaveGroup(string groupId)
        {
            return await _client.Resource("leave-group").Post(new { groupId });
        }
    }
}
