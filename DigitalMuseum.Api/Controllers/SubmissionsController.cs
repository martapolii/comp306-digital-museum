using System.ComponentModel.DataAnnotations;
using AutoMapper;
using DigitalMuseum.Data.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMuseum.Api.Controllers;

[ApiController]
[Route("api/submissions")]
public class SubmissionsController : ControllerBase
{
    private readonly SubmissionRepository _repository;
    private readonly IMapper _mapper;

    public SubmissionsController(SubmissionRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    [HttpGet]
    public ActionResult<SubmissionListItemResponse[]> GetAll()
    {
        var submissions = _mapper.Map<SubmissionListItemResponse[]>(
            _repository.GetAll());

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

        var response = _mapper.Map<SubmissionStatusResponse>(submission);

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

        return Ok(_mapper.Map<SubmissionStatusResponse>(submission));
    }

    [HttpPut("{reference}")]
    public async Task<ActionResult<SubmissionListItemResponse>> Update(
        string reference, CreateSubmissionRequest request)
    {
        var submission = await _repository.UpdateAsync(
            reference,
            request.ExhibitId.Trim(),
            request.Title.Trim(),
            request.Description.Trim());

        if (submission is null)
        {
            return NotFound();
        }

        return Ok(_mapper.Map<SubmissionListItemResponse>(submission));
    }

    [HttpPatch("{reference}")]
    public async Task<ActionResult<SubmissionStatusResponse>> UpdateStatus(
        string reference, UpdateSubmissionStatusRequest request)
    {
        var status = request.Status.Trim();

        if (status is not ("Approved" or "Rejected"))
        {
            ModelState.AddModelError(
                nameof(request.Status), "Status must be Approved or Rejected.");
            return ValidationProblem(ModelState);
        }

        var (submission, conflict) = await _repository.ReviewAsync(reference, status);

        if (conflict is not null)
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = conflict
            });
        }

        if (submission is null)
        {
            return NotFound();
        }

        return Ok(_mapper.Map<SubmissionStatusResponse>(submission));
    }

    [HttpDelete("{reference}")]
    public async Task<IActionResult> Delete(string reference)
    {
        if (!await _repository.DeleteAsync(reference))
        {
            return NotFound();
        }

        return NoContent();
    }
}

public record CreateSubmissionRequest(
    [Required] string ExhibitId,
    [Required] string Title,
    [Required] string Description);

public record SubmissionStatusResponse(string Reference, string Status);

public record UpdateSubmissionStatusRequest([Required] string Status);

public record SubmissionListItemResponse(
    string Reference,
    string ExhibitId,
    string Title,
    string Description,
    string Status);
