using Basalto.Gallery.Shared;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Basalto.Gallery.Razor.Pages;

public class ErrorModel : PageModel
{
    public void OnGet()
    {
        ViewData["Theme"] = "system";
    }
}
