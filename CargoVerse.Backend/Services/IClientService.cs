using CargoVerse.Backend.Entities.DTOs;
using CargoVerse.Backend.Entities.Models;

namespace CargoVerse.Backend.Services
{
    public interface IClientService
    {
        public Task<List<ClientModel>> GetAll();
        public Task<ClientModel> Create(ClientCreateDTO clientDTO);
        public Task<bool> Remove(int id);
    }
}
