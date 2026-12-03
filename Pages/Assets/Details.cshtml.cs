using InspectionLog.Data;
using InspectionLog.Models;
using InspectionLog.services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InspectionLog.Pages.Assets;

public class DetailsModel(AppDbContext db, LlmClient llm) : PageModel
{
    public Asset Asset { get; set; } = default!;
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var asset = await db.Assets.FindAsync(id);
        if (asset is null) return NotFound();
        Asset = asset;
        return Page();
    }
    
    // runs when the form posts with asp-page-handler="Summarize"
    public async Task<IActionResult> OnPostSummarizeAsync(int id)
    {
        var asset = await db.Assets.FindAsync(id);
        if (asset is null) return NotFound();

        var result = await llm.SummarizeAsync(asset.Notes, HttpContext.RequestAborted);
        if (result.OK)
        {
            asset.Status = result.Status;
            asset.Summary = result.Message;
            asset.SummarizedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
        }
        else
        {
            ErrorMessage = result.Message;
        }
        
        Asset = asset;
        return Page();
    }
}