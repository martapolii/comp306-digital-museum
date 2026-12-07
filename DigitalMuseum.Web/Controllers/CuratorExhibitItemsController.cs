using DigitalMuseum.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Microsoft.AspNetCore.Authorization;

namespace DigitalMuseum.Web.Controllers
{
    [Authorize(Roles = "Curator")] // restrict page to authorized curator accounts only    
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

        // uploads an image for an exhibit item
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadImage(
            [FromQuery] string? exhibitId,
            [FromRoute] string? id,
            IFormFile? file,
            CancellationToken cancellationToken,
            [FromQuery] bool returnToEdit = false)
        {
            if (string.IsNullOrWhiteSpace(exhibitId) || string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var returnAction = returnToEdit ? nameof(Edit) : nameof(Details);

            if (file is null || file.Length == 0)
            {
                TempData["ImageUploadError"] = "Choose an image to upload.";
                return RedirectToAction(returnAction, new { exhibitId, id });
            }

            try
            {
                using var form = new MultipartFormDataContent();
                form.Add(new StreamContent(file.OpenReadStream()), "file", file.FileName);

                var url = $"{ItemsUrl(exhibitId)}/{Uri.EscapeDataString(id)}/image";
                using var response = await _api.PostAsync(url, form, cancellationToken);

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return NotFound();
                }

                if (response.IsSuccessStatusCode)
                {
                    TempData["ImageUploadMessage"] = "Image uploaded.";
                }
                else
                {
                    TempData["ImageUploadError"] = response.StatusCode switch
                    {
                        HttpStatusCode.BadRequest => "Choose a non-empty JPEG or PNG image.",
                        HttpStatusCode.ServiceUnavailable => "Image storage is not configured.",
                        _ => "Could not upload the image. Please try again."
                    };
                }
            }
            catch (HttpRequestException)
            {
                TempData["ImageUploadError"] = "Could not reach the exhibit items API.";
            }

            return RedirectToAction(returnAction, new { exhibitId, id });
        }

        // removes an image from an exhibit item
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveImage(
            [FromQuery] string? exhibitId, [FromRoute] string? id, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(exhibitId) || string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            try
            {
                var url = $"{ItemsUrl(exhibitId)}/{Uri.EscapeDataString(id)}/image";
                using var response = await _api.DeleteAsync(url, cancellationToken);

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return NotFound();
                }

                if (response.IsSuccessStatusCode)
                {
                    TempData["ImageUploadMessage"] = "Image removed.";
                }
                else
                {
                    TempData["ImageUploadError"] = "Could not remove the image. Please try again.";
                }
            }
            catch (HttpRequestException)
            {
                TempData["ImageUploadError"] = "Could not reach the exhibit items API.";
            }

            return RedirectToAction(nameof(Edit), new { exhibitId, id });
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
                    Description = item.Description,
                    ImageUrl = item.ImageUrl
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
                return await ShowEditWithErrorsAsync(model);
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

            return await ShowEditWithErrorsAsync(model);
        }

        private async Task<IActionResult> ShowEditWithErrorsAsync(ExhibitItemUpdateViewModel model)
        {
            try
            {
                var url = $"{ItemsUrl(model.ExhibitId)}/{Uri.EscapeDataString(model.Id)}";
                var item = await _api.GetFromJsonAsync<ExhibitItemViewModel>(url);
                model.ImageUrl = item?.ImageUrl;
            }
            catch (HttpRequestException)
            {
                model.ImageUrl = null;
            }

            return View(nameof(Edit), model);
        }

        // Quick-Edit for Existing Exhibit Items ----------------------------------------------------------------------------

        // GET the item via Id (if it exists in this exhibit):
        [HttpGet]
        public async Task<IActionResult> QuickEdit(string? exhibitId, string? id)
        {
            if (string.IsNullOrWhiteSpace(exhibitId) || string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            return await ShowQuickEditAsync(new ExhibitItemPatchViewModel { ExhibitId = exhibitId, Id = id });
        }

        // helper method: add placeholders to the quick-edit form to show the current value of each field
        private async Task<IActionResult> ShowQuickEditAsync(ExhibitItemPatchViewModel model)
        {
            try
            {
                var item = await _api.GetFromJsonAsync<ExhibitItemViewModel>(
                    $"{ItemsUrl(model.ExhibitId)}/{Uri.EscapeDataString(model.Id)}");

                if (item is null)
                {
                    return NotFound();
                }

                ViewData["CurrentItem"] = item;
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }
            catch (HttpRequestException)
            {
                if (ModelState.IsValid)
                {
                    ModelState.AddModelError(string.Empty, "Could not load the current item values.");
                }
            }

            return View("QuickEdit", model);
        }

        // the form submits a POST request to the web app, & the web controller sends a PATCH request to the API:
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuickEdit([FromQuery] string? exhibitId, [FromRoute] string? id, ExhibitItemPatchViewModel model)
        {
            if (string.IsNullOrWhiteSpace(exhibitId) || string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            model.Id = id;
            model.ExhibitId = exhibitId;

            if (string.IsNullOrWhiteSpace(model.Title) && string.IsNullOrWhiteSpace(model.Description))
            {
                ModelState.AddModelError(string.Empty, "Edit at least one field to submit the form."); // will only work if at least 1 field is updated
                return await ShowQuickEditAsync(model);
            }

            try
            {
                using var request = new HttpRequestMessage(
                    HttpMethod.Patch, $"{ItemsUrl(exhibitId)}/{Uri.EscapeDataString(id)}"); // sends PATCH request to API

                request.Content = JsonContent.Create(new // only the fields the curator filled in are sent
                {
                    Title = string.IsNullOrWhiteSpace(model.Title) ? null : model.Title,
                    Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description
                });

                using var response = await _api.SendAsync(request);

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return NotFound();
                }

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Details), new { exhibitId, id });
                }

                ModelState.AddModelError(string.Empty, "The API could not update the item.");
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "Could not reach the exhibit items API.");
            }

            return await ShowQuickEditAsync(model);
        }

        // Delete an Exhibit Item ----------------------------------------------------------------------------

        // GET action to load the item, so the confirmation page can show its title
        [HttpGet]
        public async Task<IActionResult> Delete(string? exhibitId, string? id)
        {
            if (string.IsNullOrWhiteSpace(exhibitId) || string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            try
            {
                var item = await _api.GetFromJsonAsync<ExhibitItemViewModel>(
                    $"{ItemsUrl(exhibitId)}/{Uri.EscapeDataString(id)}");

                return item is null ? NotFound() : View(item);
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

        // POST action that calls the delete API endpoint
        [HttpPost]
        [ActionName("Delete")] // lets this and above action use the same URL (ASP.NET chooses action based on whether its a GET or POST request)
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed([FromQuery] string? exhibitId, [FromRoute] string? id)
        {
            if (string.IsNullOrWhiteSpace(exhibitId) || string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            try
            {
                using var response = await _api.DeleteAsync(
                    $"{ItemsUrl(exhibitId)}/{Uri.EscapeDataString(id)}");

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return NotFound();
                }

                response.EnsureSuccessStatusCode();
                return RedirectToAction(nameof(Index), new { exhibitId }); // back to the exhibit's item list
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, "Could not delete the item through the API.");
            }
        }

    } // class end
}
