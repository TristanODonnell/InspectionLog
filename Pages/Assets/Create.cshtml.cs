using InspectionLog.Data;
using InspectionLog.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InspectionLog.Pages.Assets;

public class CreateModel(AppDbContext db) : PageModel
{
    [BindProperty] public Asset Asset { get; set; } = new();
    
    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        db.Assets.Add(Asset);
        await db.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}