using PetAdoption.Api.Entities;
using PetAdoption.Api.Repositories;

namespace PetAdoption.Api.Services
{
    public class PetService : IPetService
    {
        private readonly IPetRepository _petRepository;
        private readonly IShelterRepository _shelterRepository;
        private readonly IUserRepository _userRepository;

        public PetService(
            IPetRepository petRepository,
            IShelterRepository shelterRepository,
            IUserRepository userRepository)
        {
            _petRepository = petRepository;
            _shelterRepository = shelterRepository;
            _userRepository = userRepository;
        }

        public async Task<Pet> CreatePetAsync(Pet pet)
        {
            // Make sure shelter exists
            var shelter = await _shelterRepository.GetByIdAsync(pet.ShelterId);
            if (shelter == null)
                throw new Exception("Shelter not found");

            pet.Id = Guid.NewGuid();
            await _petRepository.AddAsync(pet);
            return pet;
        }

        public async Task<List<Pet>> GetAllPetsAsync()
        {
            return await _petRepository.GetAllAsync(); // your repo already has Include logic
        }

        public async Task<Pet> AdoptPetAsync(Guid petId, Guid userId)
        {
            var pet = await _petRepository.GetByIdAsync(petId);
            if (pet == null) throw new Exception("Pet not found");

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) throw new Exception("User not found");

            pet.OwnerId = user.Id;
            await _petRepository.UpdateAsync(pet);

            return pet;
        }

    }

}
