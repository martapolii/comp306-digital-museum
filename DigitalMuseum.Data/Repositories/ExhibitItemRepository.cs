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

    // 4. ReplaceAsync - gives the repo a way to update/replace an existing item's info (PUT)
    public Task<bool> ReplaceAsync(ExhibitItem item)
    {
        while (_items.TryGetValue(item.Id, out var current) && current.ExhibitId == item.ExhibitId) // the item must exist in the same exhibit
        {
            var replacement = new ExhibitItem
            {
                Id = current.Id,
                ExhibitId = current.ExhibitId,
                Title = item.Title,
                Description = item.Description,
                ImageKey = current.ImageKey
            };

            if (_items.TryUpdate(item.Id, replacement, current)) // updates an existing entry > loops if more changes made before it updates
            {
                return Task.FromResult(true);
            }
        }

        return Task.FromResult(false); // returns false if no matching item in this exhibit
    }

    // 5. PatchAsync - update specific field(s) (PATCH)
    public Task<bool> PatchAsync(string exhibitId, string id, Func<ExhibitItem, ExhibitItem> applyChanges)
    {
        while (_items.TryGetValue(id, out var current) && current.ExhibitId == exhibitId) // the item must exist in this exhibit
        {
            var updated = applyChanges(current); // takes the current item & returns an updated copy

            if (_items.TryUpdate(id, updated, current)) // if another request changes the item first, reapply the patch to the latest version
            {
                return Task.FromResult(true);
            }
        }

        return Task.FromResult(false);
    }

    // 6. DELETE an item by Id within an exhibit
    public Task<bool> DeleteAsync(string exhibitId, string id)
    {
        if (_items.TryGetValue(id, out var current) && current.ExhibitId == exhibitId) // the item must exist in this exhibit
        {
            return Task.FromResult(_items.TryRemove(KeyValuePair.Create(id, current))); // removes it only if it hasn't changed in the meantime
        }

        return Task.FromResult(false);
    }

}
