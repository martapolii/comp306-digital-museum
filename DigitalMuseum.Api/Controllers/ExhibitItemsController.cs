using DigitalMuseum.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using DigitalMuseum.Api.DTOs;
using DigitalMuseum.Data.Models;

namespace DigitalMuseum.Api.Controllers;

[ApiController]
[Route("api/exhibits/{exhibitId}/items")] // every item route starts with the exhibit it belongs to
public class ExhibitItemsController : ControllerBase
{
    private readonly IExhibitItemRepository _repository; // exhibit item repository interface
    private readonly IExhibitRepository _exhibits; // used to check that the exhibit in the route exists
    private readonly IMapper _mapper; // Automapper field

    public ExhibitItemsController(IExhibitItemRepository repository, IExhibitRepository exhibits, IMapper mapper)
    {
        _repository = repository;
        _exhibits = exhibits;
        _mapper = mapper;
    }

    // GET all items in an exhibit
    [HttpGet]
    public async Task<IActionResult> GetAll(string exhibitId)
    {
        if (await _exhibits.GetByIdAsync(exhibitId) is null)
        {
            return NotFound(); // the exhibit in the route does not exist
        }

        var items = await _repository.GetByExhibitAsync(exhibitId);
        return Ok(_mapper.Map<List<ExhibitItemDto>>(items));
    }

    // GET an item by Id within an exhibit
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string exhibitId, string id)
    {
        var item = await _repository.GetByIdAsync(exhibitId, id);

        if (item is null)
        {
            return NotFound(); // no item with this Id in this exhibit
        }

        return Ok(_mapper.Map<ExhibitItemDto>(item));
    }

    // POST - save a new item under an existing exhibit
    [HttpPost]
    public async Task<ActionResult<ExhibitItemDto>> Create(string exhibitId, ExhibitItemCreateDto request)
    {
        if (await _exhibits.GetByIdAsync(exhibitId) is null)
        {
            return NotFound(); // items can only be added to an existing exhibit
        }

        var item = _mapper.Map<ExhibitItem>(request);
        item.Id = Guid.NewGuid().ToString("N");
        item.ExhibitId = exhibitId; // the route supplies the exhibit Id

        if (!await _repository.AddAsync(item))
        {
            return Conflict();
        }

        var response = _mapper.Map<ExhibitItemDto>(item);
        return CreatedAtAction(nameof(GetById), new { exhibitId, id = item.Id }, response); // 201 with the new item's details URL
    }

    // PUT - update/replace an existing item by Id, keeping it in its current exhibit
    [HttpPut("{id}")]
    public async Task<IActionResult> Replace(string exhibitId, string id, ExhibitItemUpdateDto request)
    {
        var item = _mapper.Map<ExhibitItem>(request);
        item.Id = id;
        item.ExhibitId = exhibitId; // the item stays in the exhibit from the route

        if (!await _repository.ReplaceAsync(item))
        {
            return NotFound(); // no item with this Id in this exhibit
        }

        return NoContent();
    }

}
