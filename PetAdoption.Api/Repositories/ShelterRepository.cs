using Microsoft.EntityFrameworkCore;
using PetAdoption.Api.Data;
using PetAdoption.Api.Entities;

namespace PetAdoption.Api.Repositories
{
    public class ShelterRepository : IShelterRepository
    {
        private readonly ApplicationDbContext _context;

        public ShelterRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Shelter>> GetAllAsync()
        {
            return await _context.Shelters
                .Include(s => s.Pets) // Include all pets for each shelter
                .ToListAsync();
        }

        public async Task<Shelter?> GetByIdAsync(Guid id)
        {
            return await _context.Shelters
                .Include(s => s.Pets)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task AddAsync(Shelter shelter)
        {
            await _context.Shelters.AddAsync(shelter);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Shelter shelter)
        {
            _context.Shelters.Update(shelter);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var shelter = await _context.Shelters.FindAsync(id);
            if (shelter != null)
            {
                _context.Shelters.Remove(shelter);
                await _context.SaveChangesAsync();
            }
        }
    }
}
