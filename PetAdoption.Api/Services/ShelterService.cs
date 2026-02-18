using PetAdoption.Api.Entities;
using PetAdoption.Api.Repositories;

namespace PetAdoption.Api.Services
{
    public class ShelterService : IShelterService
    {
        private readonly IShelterRepository _shelterRepository;

        public ShelterService(IShelterRepository shelterRepository)
        {
            _shelterRepository = shelterRepository;
        }

        public async Task<Shelter> CreateShelterAsync(Shelter shelter)
        {
            shelter.Id = Guid.NewGuid();
            await _shelterRepository.AddAsync(shelter);
            return shelter;
        }

        public async Task<List<Shelter>> GetAllSheltersAsync()
        {
            return await _shelterRepository.GetAllAsync();
        }

        public async Task<Shelter> GetShelterByIdAsync(Guid id)
        {
            return await _shelterRepository.GetByIdAsync(id);
        }
    }

}
