using DigitalMuseum.Data.Models;
using System.Collections.Concurrent;

namespace DigitalMuseum.Data.Repositories;

// Implementing the exhibit item repository:
public class ExhibitItemRepository : IExhibitItemRepository
{
    private readonly ConcurrentDictionary<string, ExhibitItem> _items = new()
    {
        // hard-coding one item under the seeded "dinosaurs" exhibit so we can test the 2 read functions locally first
        ["trex-skull"] = new ExhibitItem // sets the dictionary key for the seed item
        {
            Id = "trex-skull",
            ExhibitId = "dinosaurs",
            Title = "Tyrannosaurus rex skull",
            Description = "A cast of a T. rex skull from the Late Cretaceous period."
        }
    };

    // 1. GET all items for one exhibit
    public Task<IReadOnlyList<ExhibitItem>> GetByExhibitAsync(string exhibitId)
    {
        var items = _items.Values.Where(item => item.ExhibitId == exhibitId).ToArray(); // keeps only the items in this exhibit
        return Task.FromResult<IReadOnlyList<ExhibitItem>>(items);
    }

    // 2. GET a specific item by Id within an exhibit
    public Task<ExhibitItem?> GetByIdAsync(string exhibitId, string id)
    {
        _items.TryGetValue(id, out var item); // try to get item via id, otherwise 'out' will return null

        if (item is not null && item.ExhibitId != exhibitId)
        {
            item = null; // the item exists, but under a different exhibit, so treat it as not found
        }

        return Task.FromResult<ExhibitItem?>(item);
    }

    // 3. AddAsync - gives the repo a way to save (POST)
    public Task<bool> AddAsync(ExhibitItem item)
    {
        return Task.FromResult(_items.TryAdd(item.Id, item)); // returns a bool - true if item was successfully saved, false if not
    }

}
