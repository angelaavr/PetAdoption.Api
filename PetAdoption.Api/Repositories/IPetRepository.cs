using PetAdoption.Api.Entities;

namespace PetAdoption.Api.Repositories
{
    public interface IPetRepository
    {
        Task<List<Pet>> GetAllAsync();
        Task AddAsync(Pet pet);
        Task UpdateAsync(Pet pet);
        Task<Pet?> GetByIdAsync(Guid id);
    }
}
