using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System.Linq;
using System.Threading.Tasks;

namespace PokemonBot_sample.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PokeDexController : ControllerBase
    {
        private readonly CommandService _commandService;

        public PokeDexController(CommandService commandService)
        {
            _commandService = commandService;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] dynamic jsonbody)
        {
            dynamic data = JObject.Parse(jsonbody.ToString());

            if (data.@event == "onmessage")
            {
                var message = new Message
                {
                    From = data.from,
                    Body = data.body,
                    SenderName = data.sender.pushname
                };

                var parts = message.Body.Trim().Split(' ');
                if (parts.Length > 0 && parts[0].StartsWith(","))
                {
                    var command = parts[0].Substring(1);
                    var args = parts.Skip(1).ToArray();
                    await _commandService.ExecuteCommand(command, args, message);
                }
            }
            else if (data.@event == "onparticipantschanged")
            {
                // NOTE: The exact event name and payload structure may vary.
                // This is based on a common pattern.
                string groupId = data.chat;
                string action = data.action;
                string participant = data.participant;

                if (action == "add")
                {
                    await _wppConnectService.SendMessage(groupId, $"Welcome to the group, @{participant.Split('@')[0]}!");
                }
                else if (action == "remove")
                {
                    await _wppConnectService.SendMessage(groupId, $"Goodbye, @{participant.Split('@')[0]}!");
                }
            }

            return Ok();
        }
    }
}
