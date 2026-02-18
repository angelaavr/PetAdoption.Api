namespace PetAdoption.Api.Entities
{
    public class Shelter
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // 1 shelter -> many pets
        public List<Pet> Pets { get; set; } = new();
    }
}
