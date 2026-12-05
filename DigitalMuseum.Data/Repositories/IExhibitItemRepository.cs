using DigitalMuseum.Data.Models;

// Interface to define how the API will read and write (modify) Exhibit Items

namespace DigitalMuseum.Data.Repositories
{
    public interface IExhibitItemRepository
    {
        // 1. GET all items that belong to one exhibit
        Task<IReadOnlyList<ExhibitItem>> GetByExhibitAsync(string exhibitId);

        // 2. GET a specific item by id, only if it belongs to the given exhibit
        Task<ExhibitItem?> GetByIdAsync(string exhibitId, string id);

        // 3. AddAsync - gives the repo a way to save a new item (POST)
        Task<bool> AddAsync(ExhibitItem item);

        // 4. Replace/update method (PUT) - only if the item is already in the exhibit given by its ExhibitId
        Task<bool> ReplaceAsync(ExhibitItem item);

        // 5. Update specific field(s) on an existing item in the given exhibit (PATCH)
        Task<bool> PatchAsync(string exhibitId, string id, Func<ExhibitItem, ExhibitItem> applyChanges);

        // 6. DELETE an item by Id, only if it belongs to the given exhibit
        Task<bool> DeleteAsync(string exhibitId, string id);
    }
}
