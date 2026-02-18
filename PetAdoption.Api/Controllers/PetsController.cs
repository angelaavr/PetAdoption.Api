using Microsoft.AspNetCore.Mvc;
using PetAdoption.Api.Entities;
using PetAdoption.Api.Services;

namespace PetAdoption.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PetsController : Controller
    {
        private readonly IPetService _petService;

        public PetsController(IPetService petService)
        {
            _petService = petService;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePet([FromBody] Pet pet)
        {
            var createdPet = await _petService.CreatePetAsync(pet);
            return CreatedAtAction(nameof(GetAllPets), new { id = createdPet.Id }, createdPet);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPets()
        {
            var pets = await _petService.GetAllPetsAsync();
            return Ok(pets);
        }

        [HttpPost("{petId}/adopt/{userId}")]
        public async Task<IActionResult> AdoptPet(Guid petId, Guid userId)
        {
            var pet = await _petService.AdoptPetAsync(petId, userId);
            return Ok(pet);
        }

    }
}
