using DigitalMuseum.Data.Models;

// Interface to define how the API will read Exhibits

namespace DigitalMuseum.Data.Repositories
{
    public interface IExhibitRepository
    {
        // 1. GET all exhibits
        Task<IReadOnlyList<Exhibit>> GetAllAsync();

        // 2. GET a specific exhibit by id
        Task<Exhibit?> GetByIdAsync(string id);

        // 3. AddSync - gives the repo a way to save
        Task<bool> AddAsync(Exhibit exhibit); 
    }
}
