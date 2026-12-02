using DigitalMuseum.Data.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMuseum.Api.Controllers;

[ApiController]
[Route("api/exhibits")]
public class ExhibitsController : ControllerBase
{
    private readonly IExhibitRepository _repository;

    public ExhibitsController(IExhibitRepository repository)
    {
        _repository = repository;
    }

    // get all exhibits
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var exhibits = await _repository.GetAllAsync();
        return Ok(exhibits);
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

        return Ok(exhibit);
    }
}