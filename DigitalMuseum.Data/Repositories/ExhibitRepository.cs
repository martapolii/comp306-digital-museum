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
        _exhibits.TryGetValue(id, out var exhibit); // try to get exhibit via id, otherwise 'out' will return null
        return Task.FromResult<Exhibit?>(exhibit);
    }

    // 3. AddAsync - gives the repo a way to save (POST)
    public Task<bool> AddAsync(Exhibit exhibit)
    {
        return Task.FromResult(_exhibits.TryAdd(exhibit.Id, exhibit)); // returns a bool - true if exhibit was successfully saved, false if not
    }

    // 4. ReplaceAsync - gives the repo a way to update/replace an existing exhibits info (PUT)
    public Task<bool> ReplaceAsync(Exhibit exhibit)
    {
        while (_exhibits.TryGetValue(exhibit.Id, out var current))
        {
            if (_exhibits.TryUpdate(exhibit.Id, exhibit, current)) // updates an existing entry > loops if more changes made before it updates
            {
                return Task.FromResult(true);
            }
        }

        return Task.FromResult(false); // returns false if no matching Id found
    }

    // 5. PatchAsync - update specific field(s) (PATCH)
    public Task<bool> PatchAsync(string id, Func<Exhibit, Exhibit> applyChanges)
    {
        while (_exhibits.TryGetValue(id, out var current))
        {
            var updated = applyChanges(current); // takes the current exhibit & returns an updated copy

            if (_exhibits.TryUpdate(id, updated, current)) // if another request changes exhibit first, reapply the patch to the latest version
            {
                return Task.FromResult(true);
            }
        }

        return Task.FromResult(false);
    }

    // 6. DELETE an exhibit by Id
    public Task<bool> DeleteAsync(string id)
    {
        return Task.FromResult(_exhibits.TryRemove(id, out _)); // tryRemove returns true if successfull; 'out _' discards the removed exhibit
    }

}
