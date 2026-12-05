using DigitalMuseum.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace DigitalMuseum.Web.Controllers
{
    public class CuratorExhibitItemsController : Controller // purpose: gets exhibit item data from the API & passes it to the views
    {
        private readonly HttpClient _api;

        // gets the API client:
        public CuratorExhibitItemsController(IHttpClientFactory httpClientFactory)
        {
            _api = httpClientFactory.CreateClient("MuseumApi");
        }

        // builds the API address of an exhibit's items
        private static string ItemsUrl(string exhibitId) => $"api/exhibits/{Uri.EscapeDataString(exhibitId)}/items";

     // Retrieving Exhibit Item Information ----------------------------------------------------------------------------

        // fetches the exhibit & its items from the API & passes them to the view:
        public async Task<IActionResult> Index(string? exhibitId)
        {
            if (string.IsNullOrWhiteSpace(exhibitId))
            {
                return NotFound();
            }

            try
            {
                var exhibit = await _api.GetFromJsonAsync<ExhibitViewModel>( // the exhibit, so the page can show its name
                    $"api/exhibits/{Uri.EscapeDataString(exhibitId)}");

                if (exhibit is null)
                {
                    return NotFound();
                }

                ViewData["Exhibit"] = exhibit;

                var items = await _api.GetFromJsonAsync<ExhibitItemViewModel[]>(ItemsUrl(exhibitId)); // fetches the items list for this exhibit
                return View(items ?? Array.Empty<ExhibitItemViewModel>()); // passes list to the Razor view (if deserialized list is null, passes an empty array)
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }
            catch (HttpRequestException) // if request fails, sets the error message for display & returns the view with an empty list
            {
                ViewData["Error"] = "Could not load the exhibit items. Check that the API is running.";
                return View(Array.Empty<ExhibitItemViewModel>());
            }
        }

        // fetches details about a specific item in an exhibit using its Id:
        public async Task<IActionResult> Details(string? exhibitId, string? id)
        {
            if (string.IsNullOrWhiteSpace(exhibitId) || string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            try
            {
                using var response = await _api.GetAsync( // gets the HTTP response first
                    $"{ItemsUrl(exhibitId)}/{Uri.EscapeDataString(id)}");

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return NotFound();
                }

                response.EnsureSuccessStatusCode();

                var item = await response.Content.ReadFromJsonAsync<ExhibitItemViewModel>(); // read from JSON into the model only if API response is successful
                return View(item);
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, "Could not load the item from the API.");
            }
        }

        // Creating a New Exhibit Item ----------------------------------------------------------------------------

        // opens the form to add a new item to the exhibit being managed:
        [HttpGet]
        public IActionResult Create(string? exhibitId)
        {
            if (string.IsNullOrWhiteSpace(exhibitId))
            {
                return NotFound();
            }

            return View(new ExhibitItemCreateViewModel { ExhibitId = exhibitId });
        }

        // receives the new-item form, checks it, and sends it to the API:
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromQuery] string? exhibitId, ExhibitItemCreateViewModel model)
        {
            if (string.IsNullOrWhiteSpace(exhibitId))
            {
                return NotFound();
            }

            model.ExhibitId = exhibitId;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                using var response = await _api.PostAsJsonAsync(ItemsUrl(exhibitId),
                    new { model.Title, model.Description }); // the route supplies the exhibit Id, so only the item fields are sent

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return NotFound(); // the exhibit no longer exists
                }

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index), new { exhibitId }); // reloads the exhibit's item list if request is successful
                }

                ModelState.AddModelError(string.Empty, "The API could not create the item.");
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "Could not reach the exhibit items API.");
            }

            return View(model); // keeps the values the curator entered, so they can correct/retry if needed
        }

        // Editing an Existing Exhibit Item ----------------------------------------------------------------------------

        // GET action to fill in the form with the item's current values:
        [HttpGet]
        public async Task<IActionResult> Edit(string? exhibitId, string? id)
        {
            if (string.IsNullOrWhiteSpace(exhibitId) || string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            try
            {
                var item = await _api.GetFromJsonAsync<ExhibitItemViewModel>( // GET action
                    $"{ItemsUrl(exhibitId)}/{Uri.EscapeDataString(id)}");

                if (item is null)
                {
                    return NotFound();
                }

                return View(new ExhibitItemUpdateViewModel
                {
                    Id = item.Id,
                    ExhibitId = item.ExhibitId,
                    Title = item.Title,
                    Description = item.Description
                });
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, "Could not load the item from the API.");
            }
        }

        // POST action to receive the browser form & call the API:
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromQuery] string? exhibitId, [FromRoute] string? id, ExhibitItemUpdateViewModel model)
        {
            if (string.IsNullOrWhiteSpace(exhibitId) || string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            model.Id = id;
            model.ExhibitId = exhibitId;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                using var response = await _api.PutAsJsonAsync( // calls the API here, sending all editable fields
                    $"{ItemsUrl(exhibitId)}/{Uri.EscapeDataString(id)}",
                    new { model.Title, model.Description });

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return NotFound();
                }

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Details), new { exhibitId, id });
                }

                ModelState.AddModelError(string.Empty, "The API could not save the item.");
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "Could not reach the exhibit items API.");
            }

            return View(model);
        }

    } // class end
}
