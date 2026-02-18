namespace PetAdoption.Api.Entities
{
    public class Pet
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Foreign key to Shelter (required)
        public Guid ShelterId { get; set; }
        public Shelter? Shelter { get; set; } // Navigation property

        // Foreign key to User (optional)
        public Guid? OwnerId { get; set; }
        public User? Owner { get; set; }
    }
}
