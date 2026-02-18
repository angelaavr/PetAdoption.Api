using PetAdoption.Api.Entities;

namespace PetAdoption.Api.Services
{
    public interface IUserService
    {
        Task<User> CreateUserAsync(User user);
        Task<List<User>> GetAllUsersAsync();
        Task<User> GetUserByIdAsync(Guid id);
    }

}
