using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ConfluentPizza.Web.Pages;

public class LoginModel : PageModel
{
    [BindProperty]
    public string Username { get; set; } = string.Empty;
    public IActionResult OnGet()
    {
        if (HttpContext.Session.GetString("Username") != null)
        {
            return RedirectToPage("Menu");
        }

        return Page();
    }

    public IActionResult OnPost()
    {
        if (string.IsNullOrEmpty(Username))
        {
            Username = "Anonymous";
        }
        HttpContext.Session.SetString("Username", Username.Trim());
        HttpContext.Session.SetString("CustomerId", Guid.NewGuid().ToString());
        return RedirectToPage("Menu");
    }

}