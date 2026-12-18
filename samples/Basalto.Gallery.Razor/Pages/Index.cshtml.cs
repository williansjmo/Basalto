using Basalto.Gallery.Shared;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Basalto.Gallery.Razor.Pages;

public class IndexModel : PageModel
{
    public string Theme { get; private set; } = "system";

    public void OnGet(string? theme)
    {
        Theme = GalleryCatalog.NormalizeTheme(theme);
        ViewData["Theme"] = Theme;
    }
}
