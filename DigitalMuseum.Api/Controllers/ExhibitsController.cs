using DigitalMuseum.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using DigitalMuseum.Api.DTOs;
using DigitalMuseum.Data.Models;

namespace DigitalMuseum.Api.Controllers;

[ApiController]
[Route("api/exhibits")]
public class ExhibitsController : ControllerBase
{
    private readonly IExhibitRepository _repository; // repository interface
    private readonly IMapper _mapper; // Automapper field

    public ExhibitsController(IExhibitRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    // GET all exhibits
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var exhibits = await _repository.GetAllAsync();
        return Ok(_mapper.Map<List<ExhibitDto>>(exhibits));
    }

    // GET an exhibit by Id
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var exhibit = await _repository.GetByIdAsync(id);

        if (exhibit is null)
        {
            return NotFound();
        }

        return Ok(_mapper.Map<ExhibitDto>(exhibit));
    }

    // POST - save a new exhibit
    [HttpPost]
    public async Task<ActionResult<ExhibitDto>> Create(ExhibitCreateDto request)
    {
        var exhibit = _mapper.Map<Exhibit>(request);
        exhibit.Id = Guid.NewGuid().ToString("N");

        if (!await _repository.AddAsync(exhibit))
        {
            return Conflict();
        }

        var response = _mapper.Map<ExhibitDto>(exhibit);
        return CreatedAtAction(nameof(GetById), new { id = exhibit.Id }, response);
    }

    // PUT - update/replace an existing exhibit by Id
    [HttpPut("{id}")]
    public async Task<IActionResult> Replace(string id, ExhibitUpdateDto request)
    {
        var exhibit = _mapper.Map<Exhibit>(request);
        exhibit.Id = id;

        if (!await _repository.ReplaceAsync(exhibit))
        {
            return NotFound();
        }

        return NoContent();
    }

    // PATCH - update/replace specific field(s) for an existing exhibit
    [HttpPatch("{id}")]
    public async Task<IActionResult> Patch(string id, ExhibitPatchDto request)
    {
        if (request.Name is null && request.Subject is null && request.Description is null)
        {
            return BadRequest("Provide at least one field to update."); // request needs to supply atleast one non-null field (sending the same value that already exists will pass)
        }

        if (request.Name?.Trim() == "" ||
            request.Subject?.Trim() == "" ||
            request.Description?.Trim() == "")
        {
            return BadRequest("Updated fields cannot be blank."); // & can't be blank
        }

        var updated = await _repository.PatchAsync(id, current => new Exhibit
        {
            Id = current.Id,
            Name = request.Name ?? current.Name, // '??' operator keeps current value when request field is null
            Subject = request.Subject ?? current.Subject,
            Description = request.Description ?? current.Description
        });

        return updated ? NoContent() : NotFound();
    }

    // DELETE an exhibit by Id
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        return await _repository.DeleteAsync(id) ? NoContent() : NotFound();
    }

} 