using CargoVerse.Backend.Entities.DTOs;
using CargoVerse.Backend.Entities.Models;
using CargoVerse.Backend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CargoVerse.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private readonly IClientService _clientService;

        public ClientController(IClientService clientService)
        {
            _clientService = clientService;
        }

        [HttpGet]
        public Task<List<ClientModel>> GetAll()
        {
            return _clientService.GetAll();
        }

        [HttpPost]
        public Task<ClientModel> Create(ClientCreateDTO clientDTO)
        {
            return _clientService.Create(clientDTO);
        }

        [HttpDelete]
        [Route("{id}")]
        public Task<bool> Delete([FromRoute] int id)
        {
            return _clientService.Remove(id);
        }
    }
}
