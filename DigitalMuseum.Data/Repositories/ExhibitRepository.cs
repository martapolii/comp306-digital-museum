using DigitalMuseum.Data.Models;
using System.Collections.Concurrent;

namespace DigitalMuseum.Data.Repositories;

// Implementing the exhibit repository:
public class ExhibitRepository : IExhibitRepository
{
    private readonly ConcurrentDictionary<string, Exhibit> _exhibits = new()
    {
        // hard-coding one exhibit so we can test the 2 read functions locally first
        ["dinosaurs"] = new Exhibit // sets the dictionary key for the seed exhibit
        {
            Id = "dinosaurs",
            Name = "Dinosaurs",
            Subject = "Biology",
            Description = "Explore fossils from the Mesozoic Era."
        }
    };

    // 1. GET All exhibits
    public Task<IReadOnlyList<Exhibit>> GetAllAsync()
    {
        return Task.FromResult<IReadOnlyList<Exhibit>>(_exhibits.Values.ToArray());
    }

    // 2. GET a specific exhibit by Id
    public Task<Exhibit?> GetByIdAsync(string id)
    {
        _exhibits.TryGetValue(id, out var exhibit); // try to get exhibit via id, otherwise will return null
        return Task.FromResult<Exhibit?>(exhibit);
    }

    // 3. AddSync - gives the repo a way to save
    public Task<bool> AddAsync(Exhibit exhibit)
    {
        return Task.FromResult(_exhibits.TryAdd(exhibit.Id, exhibit)); // returns a bool - true if exhibit was successfully saved, false if not
    }

}
