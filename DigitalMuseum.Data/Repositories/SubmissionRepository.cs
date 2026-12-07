using System.Collections.Concurrent;
using DigitalMuseum.Data.Models;

namespace DigitalMuseum.Data.Repositories;

public class SubmissionRepository(
    IExhibitRepository exhibits, IExhibitItemRepository exhibitItems)
{
    private readonly ConcurrentDictionary<string, Submission> _submissions = new();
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

        _submissions[submission.Reference] = submission;
        return submission;
    }

    public Submission[] GetAll()
    {
        return _submissions.Values.ToArray();
    }

    public Submission? FindByReference(string reference)
    {
        return _submissions.TryGetValue(reference, out var submission)
            ? submission
            : null;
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

            _submissions[reference] = updated;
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

            _submissions[reference] = reviewed;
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
            return _submissions.TryRemove(reference, out _);
        }
        finally
        {
            _reviewLock.Release();
        }
    }
}
