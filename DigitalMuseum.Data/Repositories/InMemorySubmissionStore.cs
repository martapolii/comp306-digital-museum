using System.Collections.Concurrent;
using DigitalMuseum.Data.Models;

namespace DigitalMuseum.Data.Repositories;

// Keeps submissions in memory (the default); they are gone when the API stops.
public class InMemorySubmissionStore : ISubmissionStore
{
    private readonly ConcurrentDictionary<string, Submission> _submissions = new();

    public void Save(Submission submission) => _submissions[submission.Reference] = submission;

    public Submission[] GetAll() => _submissions.Values.ToArray();

    public Submission? Find(string reference) => _submissions.TryGetValue(reference, out var submission) ? submission : null;

    public bool Remove(string reference) => _submissions.TryRemove(reference, out _);
}
