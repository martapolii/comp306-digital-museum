using DigitalMuseum.Data.Models;

// Interface to define how the API will read and write (modify) Exhibits (the 6 required API actions)

namespace DigitalMuseum.Data.Repositories
{
    public interface IExhibitRepository
    {
        // 1. GET all exhibits
        Task<IReadOnlyList<Exhibit>> GetAllAsync();

        // 2. GET a specific exhibit by id
        Task<Exhibit?> GetByIdAsync(string id);

        // 3. AddAsync - gives the repo a way to save a new exhibit (POST)
        Task<bool> AddAsync(Exhibit exhibit);

        // 4. Replace/update method (PUT)
        Task<bool> ReplaceAsync(Exhibit exhibit);

        // 5. Update specific field(s) on an existing exhibit (PATCH)
        Task<bool> PatchAsync(string id, Func<Exhibit, Exhibit> applyChanges);

        // 6. DELETE an exhibit by Id
        Task<bool> DeleteAsync(string id);
    }
}
