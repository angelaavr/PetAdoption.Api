using PetAdoption.Api.Entities;

namespace PetAdoption.Api.Services
{
    public interface IPetService
    {
        Task<Pet> CreatePetAsync(Pet pet);
        Task<List<Pet>> GetAllPetsAsync();
        Task<Pet> AdoptPetAsync(Guid petId, Guid userId);
    }

}
