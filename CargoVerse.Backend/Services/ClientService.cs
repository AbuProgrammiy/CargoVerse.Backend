using CargoVerse.Backend.Entities.DTOs;
using CargoVerse.Backend.Entities.Models;
using CargoVerse.Backend.Persistance;

namespace CargoVerse.Backend.Services
{
    public class ClientService : IClientService
    {
        private readonly ApplicationDbContext _context;

        public ClientService(ApplicationDbContext context)
        {
            _context = context;
        }

        public Task<ClientModel> Create(ClientCreateDTO clientDTO)
        {
            ClientModel model = new ClientModel
            {
                FirstName = clientDTO.FirstName,
                LastName = clientDTO.LastName,
                Phonenumber = clientDTO.Phonenumber,
                ShippingFrom = clientDTO.ShippingFrom,
                ShippingTo = clientDTO.ShippingTo,
                Comment = clientDTO.Comment,
            };

            _context.Clients.Add(model);
            _context.SaveChanges();

            return Task.FromResult(model);
        }

        public Task<List<ClientModel>> GetAll()
        {
            return Task.FromResult(_context.Clients.ToList());
        }
    }
}
