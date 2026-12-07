using DigitalMuseum.Data.Models;

namespace DigitalMuseum.Data.Repositories;

// Where submissions are saved. SubmissionRepository keeps the review and publishing rules,
// and uses this only to save, read and remove submissions, so the storage can be in memory or DynamoDB.
public interface ISubmissionStore
{
    // saves a new submission, or replaces the one with the same Reference
    void Save(Submission submission);

    Submission[] GetAll();

    // null if there is no submission with this Reference
    Submission? Find(string reference);

    // false if there was no submission with this Reference
    bool Remove(string reference);
}
