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
        while (_submissions.TryGetValue(reference, out var current))
        {
            var updated = new Submission
            {
                Reference = current.Reference,
                ExhibitId = exhibitId,
                Title = title,
                Description = description,
                Status = current.Status
            };

            if (_submissions.TryUpdate(reference, updated, current))
            {
                return updated;
            }
        }

        return null;
    }
}