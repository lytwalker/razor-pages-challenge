using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace razor_pages_challenge.Pages;

public class ContactModel : PageModel
{
    private readonly ILogger<ContactModel> _logger;
    public ContactModel(ILogger<ContactModel> logger)
    {
        _logger = logger;
    }

    [BindProperty(SupportsGet = true)]
    public string? Name { get; set; }

    public void OnGet()
    {
        Name = Name ?? "Guest";
    }
}
