using System.ComponentModel.DataAnnotations;
using DigitalMuseum.Data.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMuseum.Api.Controllers;

[ApiController]
[Route("api/submissions")]
public class SubmissionsController : ControllerBase
{
    private readonly SubmissionRepository _repository;

    public SubmissionsController(SubmissionRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public ActionResult<SubmissionListItemResponse[]> GetAll()
    {
        var submissions = _repository.GetAll()
            .Select(submission => new SubmissionListItemResponse(
                submission.Reference,
                submission.ExhibitId,
                submission.Title,
                submission.Description,
                submission.Status))
            .ToArray();

        return Ok(submissions);
    }

    [HttpPost]
    public ActionResult<SubmissionStatusResponse> Create(
        CreateSubmissionRequest request)
    {
        var submission = _repository.Create(
            request.ExhibitId.Trim(),
            request.Title.Trim(),
            request.Description.Trim());

        var response = new SubmissionStatusResponse(
            submission.Reference, submission.Status);

        return CreatedAtAction(
            nameof(GetByReference),
            new { reference = submission.Reference },
            response);
    }

    [HttpGet("{reference}")]
    public ActionResult<SubmissionStatusResponse> GetByReference(string reference)
    {
        var submission = _repository.FindByReference(reference);

        if (submission is null)
        {
            return NotFound();
        }

        return Ok(new SubmissionStatusResponse(
            submission.Reference, submission.Status));
    }

    [HttpPut("{reference}")]
    public ActionResult<SubmissionListItemResponse> Update(
        string reference, CreateSubmissionRequest request)
    {
        var submission = _repository.Update(
            reference,
            request.ExhibitId.Trim(),
            request.Title.Trim(),
            request.Description.Trim());

        if (submission is null)
        {
            return NotFound();
        }

        return Ok(new SubmissionListItemResponse(
            submission.Reference,
            submission.ExhibitId,
            submission.Title,
            submission.Description,
            submission.Status));
    }
}

public record CreateSubmissionRequest(
    [Required] string ExhibitId,
    [Required] string Title,
    [Required] string Description);

public record SubmissionStatusResponse(string Reference, string Status);

public record SubmissionListItemResponse(
    string Reference,
    string ExhibitId,
    string Title,
    string Description,
    string Status);