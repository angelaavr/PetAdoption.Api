using PetAdoption.Api.Entities;

namespace PetAdoption.Api.Repositories
{
    public interface IShelterRepository
    {
        Task<List<Shelter>> GetAllAsync();
        Task<Shelter?> GetByIdAsync(Guid id);
        Task AddAsync(Shelter shelter);
        Task UpdateAsync(Shelter shelter);
        Task DeleteAsync(Guid id);
    }
}
