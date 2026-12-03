using DigitalMuseum.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMuseum.Web.Controllers
{
    public class CuratorExhibitsController : Controller // purpose: asks the exhibits API for the list & passes it to the Razor view, so the curator can see it 
    {
        private readonly HttpClient _api;

        public CuratorExhibitsController(IHttpClientFactory httpClientFactory)
        {
            _api = httpClientFactory.CreateClient("MuseumApi"); // gets the API client
        }
        public async Task<IActionResult> Index() 
        {
            try 
            {
                var exhibits = await _api.GetFromJsonAsync<ExhibitViewModel[]>("api/exhibits"); // fetches the exhibits
                return View(exhibits ?? Array.Empty<ExhibitViewModel>()); // passes exhbits to the Razor view (if request is null, passes an empty array)
            }
            catch (HttpRequestException) // if request fails, sets the error message for display & returns the view with an empty list
            {
                ViewData["Error"] = "Could not load exhibits. Check that the API is running."; 
                return View(Array.Empty<ExhibitViewModel>()); 
            }

        }
    }
}
