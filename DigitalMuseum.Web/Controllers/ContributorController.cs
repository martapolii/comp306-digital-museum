using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMuseum.Web.Controllers;

public class ContributorController : Controller
{
    private readonly HttpClient _api;

    public ContributorController(IHttpClientFactory httpClientFactory)
    {
        _api = httpClientFactory.CreateClient("MuseumApi");
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(
        string? exhibitId, string? title, string? description)
    {
        if (exhibitId != "dinosaurs" ||
            string.IsNullOrWhiteSpace(title) ||
            string.IsNullOrWhiteSpace(description))
        {
            ModelState.AddModelError(
                string.Empty, "Select an exhibit and fill in the title and description.");
            return View(nameof(Index));
        }

        try
        {
            using var response = await _api.PostAsJsonAsync("api/submissions", new
            {
                exhibitId,
                title = title.Trim(),
                description = description.Trim()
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

    private sealed record SubmissionResponse(string Reference, string Status);
}