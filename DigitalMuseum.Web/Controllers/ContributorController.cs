using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DigitalMuseum.Web.Controllers;

public class ContributorController : Controller
{
    private readonly HttpClient _api;

    public ContributorController(IHttpClientFactory httpClientFactory)
    {
        _api = httpClientFactory.CreateClient("MuseumApi");
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        await LoadExhibitsAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(
        string? exhibitId, string? title, string? description)
    {
        ViewData["TitleInput"] = title;
        ViewData["DescriptionInput"] = description;

        var exhibits = await LoadExhibitsAsync(exhibitId);

        if (exhibits is null)
        {
            return View(nameof(Index));
        }

        if (!exhibits.Any(exhibit => exhibit.Id == exhibitId))
        {
            ModelState.AddModelError(
                string.Empty, "Select an exhibit from the list.");
        }

        if (string.IsNullOrWhiteSpace(title) ||
            string.IsNullOrWhiteSpace(description))
        {
            ModelState.AddModelError(
                string.Empty, "Fill in the title and description.");
        }

        if (!ModelState.IsValid)
        {
            return View(nameof(Index));
        }

        try
        {
            using var response = await _api.PostAsJsonAsync("api/submissions", new
            {
                exhibitId,
                title = title!.Trim(),
                description = description!.Trim()
            });

            if (response.IsSuccessStatusCode &&
                await response.Content.ReadFromJsonAsync<SubmissionResponse>()
                    is { } submission)
            {
                TempData["SubmissionReference"] = submission.Reference;
                TempData["SubmissionStatus"] = submission.Status;
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                string.Empty, "Could not save your submission. Please try again.");
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(
                string.Empty, "Could not reach the submissions API. Check that it is running.");
        }

        return View(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> CheckStatus(string? reference)
    {
        await LoadExhibitsAsync();
        ViewData["LookupInput"] = reference;

        if (!Guid.TryParseExact(reference?.Trim(), "N", out var submissionId))
        {
            ViewData["LookupError"] = "Enter the reference from your submission confirmation.";
            return View(nameof(Index));
        }

        try
        {
            using var response = await _api.GetAsync(
                $"api/submissions/{submissionId:N}");

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                ViewData["LookupError"] = "No submission was found for that reference.";
            }
            else if (response.IsSuccessStatusCode &&
                     await response.Content.ReadFromJsonAsync<SubmissionResponse>()
                         is { } submission)
            {
                ViewData["LookupReference"] = submission.Reference;
                ViewData["LookupStatus"] = submission.Status;
            }
            else
            {
                ViewData["LookupError"] = "Could not check the status. Please try again.";
            }
        }
        catch (HttpRequestException)
        {
            ViewData["LookupError"] = "Could not reach the submissions API.";
        }

        return View(nameof(Index));
    }

    private async Task<ExhibitOption[]?> LoadExhibitsAsync(
        string? selectedExhibitId = null)
    {
        try
        {
            var exhibits = await _api.GetFromJsonAsync<ExhibitOption[]>("api/exhibits")
                ?? Array.Empty<ExhibitOption>();

            ViewData["Exhibits"] = exhibits.Select(exhibit => new SelectListItem
            {
                Value = exhibit.Id,
                Text = exhibit.Name,
                Selected = exhibit.Id == selectedExhibitId
            }).ToArray();

            return exhibits;
        }
        catch (Exception exception) when (
            exception is HttpRequestException or JsonException or TaskCanceledException)
        {
            ViewData["ExhibitError"] = "Could not load exhibits. Refresh the page to try again.";
            return null;
        }
    }

    private sealed record ExhibitOption(string Id, string Name);
    private sealed record SubmissionResponse(string Reference, string Status);
}