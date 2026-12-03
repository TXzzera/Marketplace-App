using Marketplace_App.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;

namespace Marketplace_App.Pages.Account;

public class LogoutPageModel : PageModel
{
    private readonly SignInManager<ApplicationUser> _signInManager;

    public LogoutPageModel(SignInManager<ApplicationUser> signInManager)
    {
        _signInManager = signInManager;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _signInManager.SignOutAsync();

        return Redirect("/");
    }

    public IActionResult OnGet()
    {
        return Redirect("/");
    }
}