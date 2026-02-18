namespace PetAdoption.Api.Entities
{
    public class User
    {
        public Guid Id { get; set; }   // Primary Key
        public string Name { get; set; } = string.Empty;

        // Navigation property (1 user -> many pets)
        public List<Pet> AdoptedPets { get; set; } = new();
    }
}
