using InspectionLog.Data;
using InspectionLog.services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
// after builder.Services.addRazorPages();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// typed HttpClient: the factory manages connections, LlmClient gets a configured client
builder.Services.AddHttpClient<LlmClient>(client =>
{
    var baseUrl = builder.Configuration["Llm:BaseUrl"] ?? "https://api.anthropic.com/";
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
    
    client.DefaultRequestHeaders.Add("x-api-key", builder.Configuration["Llm:ApiKey"]);
    // client.DefaultRequestHeaders.Add("x-api-key", "bad-key");

    client.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
});
var app = builder.Build();

// ---- JSON API ---- 
app.MapGet("/api/assets", async (AppDbContext db, string? type) =>
    await db.Assets
        .Where(a => type == null || a.Type == type)
        .OrderBy(a => a.Name)
        .ToListAsync());

app.MapGet("/api/assets/{id:int}", async (int id, AppDbContext db) =>
    await db.Assets.FindAsync(id) is {} asset ? Results.Ok(asset) : Results.NotFound());


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
    .WithStaticAssets();

app.Run();