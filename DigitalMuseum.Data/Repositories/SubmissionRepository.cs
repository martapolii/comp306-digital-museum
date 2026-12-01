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

    public Submission? FindByReference(string reference)
    {
        return _submissions.TryGetValue(reference, out var submission)
            ? submission
            : null;
    }
}