using Filme.Models;
using Filme.Repositories;

namespace Filme.Services
{
    public class ClientService
    {
        private readonly IClientRepository _repo;

        public ClientService(IClientRepository repo)
        {
            _repo = repo;
        }

        public Task<List<Client>> GetAllAsync() => _repo.GetAllAsync();
        public Task<Client?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

        //  Validare telefon client: exact 10 cifre, doar numerice
        public Task<Client> AddAsync(Client client)
        {
            if (string.IsNullOrWhiteSpace(client.Telefon))
                throw new Exception("Telefonul este obligatoriu.");

            if (!client.Telefon.All(char.IsDigit))
                throw new Exception("Telefonul trebuie să conțină doar cifre.");

            if (client.Telefon.Length != 10)
                throw new Exception("Telefonul trebuie să aibă exact 10 cifre.");

            return _repo.AddAsync(client);
        }

        public Task<bool> UpdateAsync(int id, Client client)
        {
            if (id != client.Id)
                return Task.FromResult(false);

            return _repo.UpdateAsync(client);
        }

        public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);
    }
}
