using DigitalMuseum.Data.Models;

namespace DigitalMuseum.Data.Repositories;

// Implementing the exhibit repository:
public class ExhibitRepository : IExhibitRepository
{
    private readonly IReadOnlyList<Exhibit> _exhibits = new List<Exhibit>
    {
        // hard-coding one exhibit so we can test the 2 read functions locally first
        new Exhibit
        {
            Id = "dinosaurs",
            Name = "Dinosaurs",
            Subject = "Biology",
            Description = "Explore fossils from the Mesozoic Era."
        }
    };

    public Task<IReadOnlyList<Exhibit>> GetAllAsync()
    {
        return Task.FromResult(_exhibits);
    }

    public Task<Exhibit?> GetByIdAsync(string id)
    {
        var exhibit = _exhibits.FirstOrDefault(exhibit => exhibit.Id == id);
        return Task.FromResult(exhibit);
    }
}
