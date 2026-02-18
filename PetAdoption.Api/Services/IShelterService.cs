using PetAdoption.Api.Entities;

namespace PetAdoption.Api.Services
{
    public interface IShelterService
    {
        Task<Shelter> CreateShelterAsync(Shelter shelter);
        Task<List<Shelter>> GetAllSheltersAsync();
        Task<Shelter> GetShelterByIdAsync(Guid id);
    }
}
