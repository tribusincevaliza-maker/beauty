using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BeautyStudio.Pages;

public class BookingModel : PageModel
{
    [BindProperty]
    public string Name { get; set; } = "";

    [BindProperty]
    public string Phone { get; set; } = "";

    [BindProperty]
    public string Service { get; set; } = "";

    [BindProperty]
    public string Date { get; set; } = "";

    public bool Submitted { get; set; }

    public void OnGet()
    {
    }

    public void OnPost()
    {
        Submitted = true;
    }
}
