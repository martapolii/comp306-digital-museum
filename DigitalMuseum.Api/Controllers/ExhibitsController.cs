using DigitalMuseum.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using DigitalMuseum.Api.DTOs;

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

    // get all exhibits
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var exhibits = await _repository.GetAllAsync();
        return Ok(_mapper.Map<List<ExhibitDto>>(exhibits));
    }

    // get an exhibit by Id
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
}