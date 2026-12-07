using DigitalMuseum.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using DigitalMuseum.Api.DTOs;
using DigitalMuseum.Data.Models;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;

namespace DigitalMuseum.Api.Controllers;

[ApiController]
[Route("api/exhibits/{exhibitId}/items")] // every item route starts with the exhibit it belongs to
public class ExhibitItemsController : ControllerBase
{
    private readonly IExhibitItemRepository _repository; // exhibit item repository interface
    private readonly IExhibitRepository _exhibits; // used to check that the exhibit in the route exists
    private readonly IMapper _mapper; // Automapper field
    private readonly IAmazonS3 _s3;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ExhibitItemsController> _logger;

    public ExhibitItemsController(
        IExhibitItemRepository repository, 
        IExhibitRepository exhibits, 
        IMapper mapper,
        IAmazonS3 s3,
        IConfiguration configuration,
        ILogger<ExhibitItemsController> logger)
    {
        _repository = repository;
        _exhibits = exhibits;
        _mapper = mapper;
        _s3 = s3;
        _configuration = configuration;
        _logger = logger;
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

    // PATCH - update specific field(s) for an existing item
    [HttpPatch("{id}")]
    public async Task<IActionResult> Patch(string exhibitId, string id, ExhibitItemPatchDto request)
    {
        if (request.Title is null && request.Description is null)
        {
            return BadRequest("Provide at least one field to update."); // request needs to supply at least one non-null field
        }

        if (request.Title?.Trim() == "" || request.Description?.Trim() == "")
        {
            return BadRequest("Updated fields cannot be blank."); // & can't be blank
        }

        var updated = await _repository.PatchAsync(exhibitId, id, current => new ExhibitItem
        {
            Id = current.Id,
            ExhibitId = current.ExhibitId, // the item stays in its exhibit
            Title = request.Title ?? current.Title, // '??' operator keeps current value when request field is null
            Description = request.Description ?? current.Description,
            ImageKey = current.ImageKey
        });

        return updated ? NoContent() : NotFound();
    }

    // DELETE an item by Id, only if it belongs to the exhibit in the route
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string exhibitId, string id)
    {
        return await _repository.DeleteAsync(exhibitId, id) ? NoContent() : NotFound();
    }

    // inject the IAmazonS3 client & read the bucket
    [HttpPost("{id}/image")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadImage(
     string exhibitId,
     string id,
     IFormFile? file,
     CancellationToken cancellationToken)
    {
        // find the item by ID, return 404 if missing or belongs to another exhibit
        var item = await _repository.GetByIdAsync(exhibitId, id);
        if (item is null)
        {
            return NotFound();
        }
        // require a nonempty jpeg or png under 5MB
        if (file is null || file.Length == 0)
        {
            return BadRequest("Choose an image to upload.");
        }
        if (file.Length > 5 * 1024 * 1024)
        {
            return BadRequest("Image must be 5MB or smaller.");
        }
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (extension is not(".jpg" or ".jpeg" or ".png"))
        {
            return BadRequest("Invalid file type. Only JPEG and PNG images allowed.");
        }

        // open the file stream and read the first few bytes to check the signature
        using var fileStream = file.OpenReadStream(); 
        var header = new byte[8];
        var bytesRead = await fileStream.ReadAtLeastAsync(
            header, header.Length, throwOnEndOfStream: false,
            cancellationToken: cancellationToken);

        // check the file signature to ensure it's a valid JPEG or PNG
        byte[] pngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        var isPng = bytesRead == header.Length && header.SequenceEqual(pngSignature);
        var isJpeg = bytesRead >= 3
            && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;

        // ensure the file extension matches the actual image type
        var expectsPng = extension == ".png";
        if ((expectsPng && !isPng) || (!expectsPng && !isJpeg))
        {
            return BadRequest("The image contents must match its file extension.");
        }

        // get the S3 bucket name from configuration, return 503 if missing
        var bucketName = _configuration["MuseumImages:BucketName"];
        if (string.IsNullOrWhiteSpace(bucketName))
        {
            return Problem(
                title: "Image storage is not configured.",
                statusCode: StatusCodes.Status503ServiceUnavailable);
        }

        // generate a unique S3 key for the image
        var imageKey = $"exhibit-images/{item.ExhibitId}/{item.Id}/{Guid.NewGuid():N}{extension}";

        // try to upload the image to S3, return 502 if S3 fails 
        fileStream.Position = 0; // Start from byte zero so S3 gets the complete image
        try
        {
            await _s3.PutObjectAsync(new PutObjectRequest
            {
                BucketName = bucketName,
                Key = imageKey,
                InputStream = fileStream,
                ContentType = expectsPng ? "image/png" : "image/jpeg"
            }, cancellationToken);
        }
        catch (Exception exception) when (
            exception is AmazonServiceException or AmazonClientException or HttpRequestException)
        {
            _logger.LogError(exception, "Could not upload the image for item {ItemId}.", id);
            return Problem(
                title: "The image could not be uploaded. Please try again.",
                statusCode: StatusCodes.Status502BadGateway);
        }

        // update the item in the database with the new image key, keeping existing title & description
        var updated = await _repository.PatchAsync(exhibitId, id, current => new ExhibitItem
        {
            Id = current.Id,
            ExhibitId = current.ExhibitId,
            Title = current.Title,
            Description = current.Description,
            ImageKey = imageKey
        });
        if (updated)
        {
            return NoContent(); // return 204 is successful
        }

        // safeguard for if the item is deleted while the image is uploading
        try
        {
            using var cleanupTimeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            await _s3.DeleteObjectAsync(bucketName, imageKey, cleanupTimeout.Token);
        }
        catch (Exception exception) when (
            exception is AmazonServiceException or AmazonClientException
                or HttpRequestException or OperationCanceledException)
        {
            _logger.LogWarning(exception, "Could not clean up uploaded image {ImageKey}.", imageKey);
        }

        return NotFound();
    }




}


