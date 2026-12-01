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
}

public record CreateSubmissionRequest(
    [Required] string ExhibitId,
    [Required] string Title,
    [Required] string Description);

public record SubmissionStatusResponse(string Reference, string Status);