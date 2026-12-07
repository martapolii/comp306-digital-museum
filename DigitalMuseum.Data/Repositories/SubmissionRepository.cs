using DigitalMuseum.Data.Models;

namespace DigitalMuseum.Data.Repositories;

public class SubmissionRepository(
    IExhibitRepository exhibits, IExhibitItemRepository exhibitItems, ISubmissionStore store)
{
    // Keep a submission's exhibit and content stable while it is being published.
    private readonly SemaphoreSlim _reviewLock = new(1);

    public Submission Create(string exhibitId, string title, string description)
    {
        var submission = new Submission
        {
            Reference = Guid.NewGuid().ToString("N"),
            ExhibitId = exhibitId,
            Title = title,
            Description = description,
            Status = "Pending"
        };

        store.Save(submission);
        return submission;
    }

    public Submission[] GetAll()
    {
        return store.GetAll();
    }

    public Submission? FindByReference(string reference)
    {
        return store.Find(reference);
    }

    public async Task<Submission?> UpdateAsync(
        string reference, string exhibitId, string title, string description)
    {
        await _reviewLock.WaitAsync();
        try
        {
            var current = FindByReference(reference);
            if (current is null)
            {
                return null;
            }

            var updated = new Submission
            {
                Reference = current.Reference,
                ExhibitId = exhibitId,
                Title = title,
                Description = description,
                Status = current.Status
            };

            store.Save(updated);
            return updated;
        }
        finally
        {
            _reviewLock.Release();
        }
    }

    public async Task<(Submission? Submission, string? Conflict)> ReviewAsync(
        string reference, string status)
    {
        await _reviewLock.WaitAsync();
        try
        {
            var current = FindByReference(reference);
            if (current is null || current.Status == status)
            {
                return (current, null);
            }

            if (current.Status == "Approved")
            {
                return (null, "This submission has already been published.");
            }

            if (status == "Approved")
            {
                if (await exhibits.GetByIdAsync(current.ExhibitId) is null)
                {
                    return (null, "The selected exhibit no longer exists.");
                }

                var item = new ExhibitItem
                {
                    Id = current.Reference,
                    ExhibitId = current.ExhibitId,
                    Title = current.Title,
                    Description = current.Description
                };

                if (!await exhibitItems.AddAsync(item))
                {
                    return (null, "Could not publish the exhibit item.");
                }
            }

            var reviewed = new Submission
            {
                Reference = current.Reference,
                ExhibitId = current.ExhibitId,
                Title = current.Title,
                Description = current.Description,
                Status = status
            };

            store.Save(reviewed);
            return (reviewed, null);
        }
        finally
        {
            _reviewLock.Release();
        }
    }

    public async Task<bool> DeleteAsync(string reference)
    {
        await _reviewLock.WaitAsync();
        try
        {
            return store.Remove(reference);
        }
        finally
        {
            _reviewLock.Release();
        }
    }
}
