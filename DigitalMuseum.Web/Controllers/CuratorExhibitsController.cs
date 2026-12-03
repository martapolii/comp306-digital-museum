using DigitalMuseum.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace DigitalMuseum.Web.Controllers
{
    public class CuratorExhibitsController : Controller // purpose: gets exhibit data from the API & passes it to the views 
    {
        private readonly HttpClient _api;

        // gets the API client:
        public CuratorExhibitsController(IHttpClientFactory httpClientFactory)
        {
            _api = httpClientFactory.CreateClient("MuseumApi"); 
        }

    // Retrieving Exhibit Information --------------------------------------

        // fetches the list info from the API & passes it to the view:
        public async Task<IActionResult> Index() 
        {
            try 
            {
                var exhibits = await _api.GetFromJsonAsync<ExhibitViewModel[]>("api/exhibits"); // fetches the exhibits list
                return View(exhibits ?? Array.Empty<ExhibitViewModel>()); // passes list to the Razor view (if deserealized list is null, passes an empty array)
            }
            catch (HttpRequestException) // if request fails, sets the error message for display & returns the view with an empty list
            {
                ViewData["Error"] = "Could not load exhibits. Check that the API is running."; 
                return View(Array.Empty<ExhibitViewModel>()); 
            }

        }

        // fetches details about a specific exhibit using its Id: 
        public async Task<IActionResult> Details(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            try
            {
                using var response = await _api.GetAsync( // gets the HTTP response first 
                    $"api/exhibits/{Uri.EscapeDataString(id)}");

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return NotFound();
                }

                response.EnsureSuccessStatusCode();

                var exhibit = await response.Content.ReadFromJsonAsync<ExhibitViewModel>(); // read from JSON into the model only if API response is successful
                return View(exhibit);
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, "Could not load the exhibit from the API.");
            }
        }

    // Creating a New Exhibit --------------------------------------

        // opens the form to create a new exhibit:
        [HttpGet]
        public IActionResult Create()
        {
            return View(new ExhibitCreateViewModel());
        }

        // recieves the new-exhibit form, checks it, and sends it to the API:
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ExhibitCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                using var response = await _api.PostAsJsonAsync("api/exhibits", model);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index)); // reloads the exhibist list if request is successful
                }

                ModelState.AddModelError(string.Empty, "The API could not create the exhibit.");
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "Could not reach the exhibits API.");
            }

            return View(model); // keeps the values the curator entered, so they can correct/retry if needed
        }

     // Editing an Existing Exhibit --------------------------------------
        
        // GET action to fill in the form:
        [HttpGet]
        public async Task<IActionResult> Edit(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            try
            {
                var exhibit = await _api.GetFromJsonAsync<ExhibitViewModel>( // GET action
                    $"api/exhibits/{Uri.EscapeDataString(id)}");

                if (exhibit is null)
                {
                    return NotFound();
                }

                return View(new ExhibitUpdateViewModel
                {
                    Id = exhibit.Id,
                    Name = exhibit.Name,
                    Subject = exhibit.Subject,
                    Description = exhibit.Description
                });
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, "Could not load the exhibit from the API.");
            }
        }

        // POST action to recieve the browser form & call the API:
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] string? id, ExhibitUpdateViewModel model)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            model.Id = id;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                using var response = await _api.PutAsJsonAsync( // calls the API here
                    $"api/exhibits/{Uri.EscapeDataString(id)}",
                    new { model.Name, model.Subject, model.Description });

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return NotFound();
                }

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Details), new { id });
                }

                ModelState.AddModelError(string.Empty, "The API could not save the exhibit.");
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "Could not reach the exhibits API.");
            }

            return View(model);
        }



    }
}
