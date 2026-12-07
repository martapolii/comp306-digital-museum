using DigitalMuseum.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace DigitalMuseum.Web.Controllers
{
    public class VisitorController : Controller
    {
        private static readonly string[] Subjects = { "History", "Biology", "Art" };
        private readonly HttpClient _api;

        // gets the same API client used by the curator pages
        public VisitorController(IHttpClientFactory httpClientFactory)
        {
            _api = httpClientFactory.CreateClient("MuseumApi");
        }

        // Method to show the subjects for the visitor to pick from
        [HttpGet]
        public IActionResult Index()
        {
            return View(Subjects);
        }

        // Method to show the exhibits for a subject the visitor picked
        [HttpGet]
        public async Task<IActionResult> Subject(string? subject)
        {
            var selectedSubject = Subjects.FirstOrDefault(name =>
                string.Equals(name, subject?.Trim(), StringComparison.OrdinalIgnoreCase));

            if (selectedSubject is null)
            {
                return ShowProblem("Choose History, Biology, or Art to browse exhibits.");
            }

            try
            {
                var exhibits = await _api.GetFromJsonAsync<ExhibitViewModel[]>("api/exhibits")
                    ?? Array.Empty<ExhibitViewModel>();

                // keeps only the exhibits for the subject the visitor picked
                var matchingExhibits = exhibits.Where(exhibit =>
                    string.Equals(exhibit.Subject?.Trim(), selectedSubject, StringComparison.OrdinalIgnoreCase))
                    .ToArray();

                ViewData["Subject"] = selectedSubject;
                return View(matchingExhibits);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                return ApiUnavailable();
            }
        }

        // Method to show the details of a specific exhibit
        [HttpGet]
        public async Task<IActionResult> Exhibit(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return ShowProblem("Choose an exhibit to see its details.");
            }

            var exhibitUrl = $"api/exhibits/{Uri.EscapeDataString(id)}";
            ExhibitViewModel? exhibit = null;

            try
            {
                exhibit = await _api.GetFromJsonAsync<ExhibitViewModel>(exhibitUrl);
                if (exhibit is null)
                {
                    return ShowProblem("We couldn't find that exhibit.");
                }

                // the items endpoint already filters by exhibit ID
                var items = await _api.GetFromJsonAsync<ExhibitItemViewModel[]>($"{exhibitUrl}/items")
                    ?? Array.Empty<ExhibitItemViewModel>();

                return View(new VisitorExhibitViewModel
                {
                    Exhibit = exhibit,
                    Items = items
                });
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                return ShowProblem("We couldn't find that exhibit.", subject: exhibit?.Subject);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                return ApiUnavailable(subject: exhibit?.Subject);
            }
        }

        // Method to show the details of a specific item within an exhibit
        [HttpGet]
        public async Task<IActionResult> Item(string? exhibitId, string? id)
        {
            if (string.IsNullOrWhiteSpace(exhibitId))
            {
                return ShowProblem("Choose an exhibit to see its items.");
            }

            if (string.IsNullOrWhiteSpace(id))
            {
                return ShowProblem("Choose an item to see its details.", exhibitId: exhibitId);
            }

            // the API uses both IDs to look up the item in its exhibit
            var itemUrl = $"api/exhibits/{Uri.EscapeDataString(exhibitId)}/items/{Uri.EscapeDataString(id)}";

            try
            {
                var item = await _api.GetFromJsonAsync<ExhibitItemViewModel>(itemUrl);
                return item is null
                    ? ShowProblem("We couldn't find that item in this exhibit.", exhibitId: exhibitId)
                    : View(item);
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                return ShowProblem("We couldn't find that item in this exhibit.", exhibitId: exhibitId);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                return ApiUnavailable(exhibitId: exhibitId);
            }
        }

        // shows a 503 Service Unavailable page with a message and optional subject/exhibit info
        private IActionResult ApiUnavailable(string? subject = null, string? exhibitId = null)
        {
            return ShowProblem("The museum is temporarily unavailable. Please try again.",
                StatusCodes.Status503ServiceUnavailable, subject, exhibitId);
        }

        // keeps the error status and shows a Back link with the info we have
        private IActionResult ShowProblem(string message, int statusCode = StatusCodes.Status404NotFound,
            string? subject = null, string? exhibitId = null)
        {
            Response.StatusCode = statusCode;
            ViewData["Title"] = statusCode == StatusCodes.Status404NotFound ? "Page not found" : "Museum unavailable";
            ViewData["Subject"] = subject;
            ViewData["ExhibitId"] = exhibitId;
            return View("Problem", model: message);
        }
    }
}
