using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMuseum.Web.Controllers;

public class CuratorSubmissionsController : Controller
{
    private readonly HttpClient _api;

    public CuratorSubmissionsController(IHttpClientFactory httpClientFactory)
    {
        _api = httpClientFactory.CreateClient("MuseumApi");
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        try
        {
            var submissions = await _api.GetFromJsonAsync<SubmissionRow[]>(
                "api/submissions");

            return View(submissions ?? Array.Empty<SubmissionRow>());
        }
        catch (Exception exception) when (
            exception is HttpRequestException or JsonException or TaskCanceledException)
        {
            ViewData["LoadError"] =
                "Could not load submissions. Check that the API is running and refresh the page.";

            return View(Array.Empty<SubmissionRow>());
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Review(string? reference, string? status)
    {
        if (!Guid.TryParseExact(reference, "N", out var submissionId) ||
            status is not ("Approved" or "Rejected"))
        {
            TempData["ReviewError"] = "Invalid submission reference or review decision.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Patch, $"api/submissions/{submissionId:N}")
            {
                Content = JsonContent.Create(new { status })
            };

            using var response = await _api.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                TempData["ReviewMessage"] = $"Submission status updated to {status}.";
            }
            else if (response.StatusCode == HttpStatusCode.NotFound)
            {
                TempData["ReviewError"] = "This submission could not be found.";
            }
            else
            {
                TempData["ReviewError"] = "Could not update the submission. Please try again.";
            }
        }
        catch (Exception exception) when (
            exception is HttpRequestException or TaskCanceledException)
        {
            TempData["ReviewError"] =
                "Could not reach the submissions API. Check that it is running.";
        }

        return RedirectToAction(nameof(Index));
    }

    public sealed record SubmissionRow(
        string Reference,
        string ExhibitId,
        string Title,
        string Description,
        string Status);
}