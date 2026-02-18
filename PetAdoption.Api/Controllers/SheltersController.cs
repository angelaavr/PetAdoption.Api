using Microsoft.AspNetCore.Mvc;
using PetAdoption.Api.Entities;
using PetAdoption.Api.Services;

[ApiController]
[Route("api/shelters")]
public class ShelterController : ControllerBase
{
    private readonly IShelterService _shelterService;

    public ShelterController(IShelterService shelterService)
    {
        _shelterService = shelterService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateShelter([FromBody] Shelter shelter)
    {
        var created = await _shelterService.CreateShelterAsync(shelter);
        return CreatedAtAction(nameof(GetAllShelters), new { id = created.Id }, created);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllShelters()
    {
        var shelters = await _shelterService.GetAllSheltersAsync();
        return Ok(shelters);
    }
}
