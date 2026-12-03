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




    }
}
