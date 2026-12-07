using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMuseum.Web.Controllers;

// Controller for curator log in and log out, using cookie authenticatio to mabage sessions
public class CuratorAccountController : Controller
{
    private readonly IConfiguration _configuration;

    public CuratorAccountController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    // GET: /CuratorAccount/Login - displays the login form
    [HttpGet]
    public IActionResult Login(string? returnUrl)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    // POST: /CuratorAccount/Login - handles the login form submission
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string? username, string? password, string? returnUrl)
    {
        ViewData["ReturnUrl"] = returnUrl;
        var expectedUsername = _configuration["Curator:Username"];
        var expectedPassword = _configuration["Curator:Password"];

        if (string.IsNullOrEmpty(expectedUsername) || string.IsNullOrEmpty(expectedPassword)
            || username != expectedUsername || password != expectedPassword)
        {
            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return View();
        }
        // Create claims for the authenticated curator
        var identity = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.Name, expectedUsername),
                new Claim(ClaimTypes.Role, "Curator")
            ],
            CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme, // sign in the curator with cookie authentication
            new ClaimsPrincipal(identity));

        if (Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("Index", "CuratorExhibits");
    }

    // POST: /CuratorAccount/Logout - handles curator logout
    [Authorize(Roles = "Curator")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }
}
