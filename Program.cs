
using Marketplace_App.Components;
using Marketplace_App.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Marketplace_App.Models;

var builder = WebApplication.CreateBuilder(args);

// that's the connection string for the database
builder.Services.AddDbContext<MarketplaceDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Authentication and authorization
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<MarketplaceDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

// razor components
builder.Services.AddRazorPages(options =>
{
    options.RootDirectory = "/Authentication";
});
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

var app = builder.Build();

// configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorPages();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

// roles to define the access of the website
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<MarketplaceDbContext>();

    await dbContext.Database.MigrateAsync();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles = { "User", "Seller", "Admin" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var adminUser = await userManager.FindByEmailAsync("bruno123@gmail.com");

   if (adminUser == null)
    {
        Console.WriteLine("ADMIN USER NOT FOUND");
    }
    else
    {
        var result = await userManager.AddToRoleAsync(adminUser, "Admin");

        Console.WriteLine($"ADMIN ROLE RESULT: {result.Succeeded}");
        Console.WriteLine(string.Join(", ", result.Errors.Select(e => e.Description)));
    }
}

app.Run();