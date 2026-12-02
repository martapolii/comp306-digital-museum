using DigitalMuseum.Data.Models;

// Interface to define how the API will read Exhibits

namespace DigitalMuseum.Data.Repositories
{
    public interface IExhibitRepository
    {
        Task<IReadOnlyList<Exhibit>> GetAllAsync();
        Task<Exhibit?> GetByIdAsync(string id);
    }
}
