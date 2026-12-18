using Basalto.Gallery.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Basalto.Gallery.Razor.Pages;

public class ControlsModel : PageModel
{
    public GalleryControl? Control { get; private set; }

    public IActionResult OnGet(string slug, string? theme)
    {
        ViewData["Theme"] = GalleryCatalog.NormalizeTheme(theme);
        Control = GalleryCatalog.Find(slug);
        return Control is null ? NotFound() : Page();
    }
}
