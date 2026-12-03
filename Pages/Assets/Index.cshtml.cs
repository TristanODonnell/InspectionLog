using InspectionLog.Data;
using InspectionLog.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace InspectionLog.Pages.Assets;

public class IndexModel(AppDbContext db) : PageModel
{
    public IList<Asset> Assets { get; set; } = [];
    
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }
    
    [BindProperty(SupportsGet = true)]
    public string? AssetType { get; set; }

    public async Task OnGetAsync()
    {
        var query = db.Assets.AsQueryable();
        if (!string.IsNullOrWhiteSpace(Search))
            query = query.Where(a => a.Name.Contains(Search));
        if (!string.IsNullOrWhiteSpace(AssetType))
            query = query.Where(a => a.Type == AssetType);
        
        Assets = await query.OrderBy(a => a.Name).ToListAsync();
    }
}