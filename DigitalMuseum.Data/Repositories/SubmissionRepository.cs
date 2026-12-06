using System.Collections.Concurrent;
using DigitalMuseum.Data.Models;

namespace DigitalMuseum.Data.Repositories;

public class SubmissionRepository
{
    private readonly ConcurrentDictionary<string, Submission> _submissions = new();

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

    public Submission? Update(
        string reference, string exhibitId, string title, string description)
    {
        return ApplyUpdate(
            reference,
            exhibitId: exhibitId,
            title: title,
            description: description);
    }

    public Submission? UpdateStatus(string reference, string status)
    {
        return ApplyUpdate(reference, status: status);
    }

    public bool Delete(string reference)
    {
        return _submissions.TryRemove(reference, out _);
    }

    private Submission? ApplyUpdate(
        string reference,
        string? exhibitId = null,
        string? title = null,
        string? description = null,
        string? status = null)
    {
        while (_submissions.TryGetValue(reference, out var current))
        {
            var updated = new Submission
            {
                Reference = current.Reference,
                ExhibitId = exhibitId ?? current.ExhibitId,
                Title = title ?? current.Title,
                Description = description ?? current.Description,
                Status = status ?? current.Status
            };

            if (_submissions.TryUpdate(reference, updated, current))
            {
                return updated;
            }
        }

        return null;
    }
}