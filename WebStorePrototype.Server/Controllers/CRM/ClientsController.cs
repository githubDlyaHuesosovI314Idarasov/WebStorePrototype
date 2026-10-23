using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Refit;
using WebStorePrototype.Server.Models.API.QueryParams;
using WebStorePrototype.Server.Models.CRM_API.Data;
using WebStorePrototype.Server.Models.DTO_s.CRM;
using WebStorePrototype.Server.Services.API.CRM;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace WebStorePrototype.Server.Controllers.CRM
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsController : ControllerBase
    {
        private readonly IClientsAPIService _clientsService;
        public ClientsController(CRMSettings settings, IMapper mapper)
        {
            _clientsService = RestService.For<IClientsAPIService>(settings.Entrypoint);
        }

        [HttpGet]
        public async Task<IActionResult> GetClientsAsync([Query] GetClientsQueryParams queryParams) {

            var result = await _clientsService.GetClients(queryParams);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> PostClientsAsync([FromRoute(Name = "office_hash_id")] String officeId, [FromBody] ClientAttributes body)
        {
            var result = await _clientsService.PostClients(officeId, body);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetClient([FromRoute(Name = "id")] Int64 id)
        {
           Client client = await _clientsService.GetClient(id);
           return Ok(client);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchClient([FromRoute(Name = "id")] Int64 id)
        {
            var result = await _clientsService.PatchClient(id);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClient([FromRoute(Name = "id")] Int64 id)
        {
            var result = await _clientsService.DeleteClient(id);
            return Ok(result);
        }

        [HttpPost("{client_id}/comments")]
        public async Task<IActionResult> PostClientComments([FromRoute(Name = "client_id")] Int64 id, [FromBody] Comment body)
        {
            var result = await _clientsService.PostClientComments(id, body);
            return Ok(result);
        }

        [HttpGet("statuses")]
        public async Task<IActionResult> GetClientsStatuses() {
        
            var result = await _clientsService.GetClientsStatuses();
            return Ok(result);
        }
    }
}
