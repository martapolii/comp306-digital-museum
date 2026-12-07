using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace DigitalMuseum.Web.Controllers;

[Authorize(Roles = "Curator")] // restrict page to authorized curator accounts only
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
        SubmissionRow[] submissions;

        try
        {
            submissions = await _api.GetFromJsonAsync<SubmissionRow[]>(
                "api/submissions") ?? Array.Empty<SubmissionRow>();
        }
        catch (Exception exception) when (
            exception is HttpRequestException or JsonException or TaskCanceledException)
        {
            ViewData["LoadError"] =
                "Could not load submissions. Check that the API is running.";
            return View(new ReviewPage(Array.Empty<SubmissionRow>(), Array.Empty<ExhibitOption>()));
        }

        var exhibits = Array.Empty<ExhibitOption>();

        try
        {
            exhibits = await _api.GetFromJsonAsync<ExhibitOption[]>(
                "api/exhibits") ?? Array.Empty<ExhibitOption>();
        }
        catch (Exception exception) when (
            exception is HttpRequestException or JsonException or TaskCanceledException)
        {
            ViewData["ExhibitError"] =
                "Could not load exhibits. You can still edit titles and descriptions.";
        }

        return View(new ReviewPage(submissions, exhibits));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Review(string? reference, string? status)
    {
        if (status is not ("Approved" or "Rejected"))
        {
            TempData["ReviewError"] = "Choose a valid review decision.";
            return Task.FromResult<IActionResult>(RedirectToAction(nameof(Index)));
        }

        return SendChangeAsync(reference, HttpMethod.Patch,
            $"Submission status updated to {status}.", new { status });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        string? reference, string? exhibitId, string? title, string? description)
    {
        if (string.IsNullOrWhiteSpace(exhibitId) ||
            string.IsNullOrWhiteSpace(title) ||
            string.IsNullOrWhiteSpace(description))
        {
            TempData["ReviewError"] = "Select an exhibit and fill in the title and description.";
            return RedirectToAction(nameof(Index));
        }

        return await SendChangeAsync(reference, HttpMethod.Put, "Submission updated.", new
        {
            exhibitId = exhibitId.Trim(),
            title = title.Trim(),
            description = description.Trim()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Delete(string? reference)
    {
        return SendChangeAsync(reference, HttpMethod.Delete, "Submission deleted.");
    }

    private async Task<IActionResult> SendChangeAsync(
        string? reference, HttpMethod method, string successMessage, object? body = null)
    {
        if (!Guid.TryParseExact(reference, "N", out var submissionId))
        {
            TempData["ReviewError"] = "Invalid submission reference.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            using var request = new HttpRequestMessage(
                method, $"api/submissions/{submissionId:N}");

            if (body is not null)
            {
                request.Content = JsonContent.Create(body);
            }

            using var response = await _api.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                TempData["ReviewMessage"] = successMessage;
            }
            else if (response.StatusCode == HttpStatusCode.NotFound)
            {
                TempData["ReviewError"] = "This submission could not be found.";
            }
            else
            {
                TempData["ReviewError"] = "Could not save the change. Please try again.";
            }
        }
        catch (Exception exception) when (
            exception is HttpRequestException or TaskCanceledException)
        {
            TempData["ReviewError"] = "Could not reach the submissions API.";
        }

        return RedirectToAction(nameof(Index));
    }

    public sealed record ReviewPage(SubmissionRow[] Submissions, ExhibitOption[] Exhibits);

    public sealed record SubmissionRow(
        string Reference, string ExhibitId, string Title, string Description, string Status);

    public sealed record ExhibitOption(string Id, string Name);
}
