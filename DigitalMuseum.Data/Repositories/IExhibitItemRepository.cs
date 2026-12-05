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
    }
}
