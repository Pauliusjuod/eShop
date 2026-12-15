using eShop.Components;
using eShop.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme).AddIdentityCookies();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/login";
    options.AccessDeniedPath = "/access-denied";
});
builder.Services.AddIdentityCore<IdentityUser>().AddRoles<IdentityRole>().AddEntityFrameworkStores<AppDbContext>().AddSignInManager();
builder.Services.AddAuthorization();
builder.Services.AddScoped<StatisticsService>();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite("Data source=eshop.db"));

builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<CategoryState>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{

    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    if (!db.Products.Any())
    {
        db.Products.AddRange(
    new Product { Name = "Marškinėliai", Price = 19.99m, Description = "Medvilniniai marškinėliai", ImageUrl = "/images/tshirt.jpg", Category = "Drabuziai" },
    new Product { Name = "Džinsai", Price = 49.90m, Description = "Klasikiniai tiesaus kirpimo džinsai iš tamsiai mėlyno džinso", ImageUrl = "/images/jeans.jpg", Category = "Drabuziai" },
    new Product { Name = "Džemperis su gobtuvu", Price = 39.90m, Description = "Šiltas medvilninis džemperis su gobtuvu ir didele kišene", ImageUrl = "/images/hoodie.jpg", Category = "Drabuziai" },
    new Product { Name = "Striukė", Price = 69.90m, Description = "Lengva vėjui atspari striukė pavasariui ir rudeniui", ImageUrl = "/images/jacket.jpg", Category = "Drabuziai" },
    new Product { Name = "Kepurė", Price = 12.50m, Description = "Vasarinė kepurė nuo saulės", ImageUrl = "/images/cap.jpg", Category = "Aksesuarai" },
    new Product { Name = "Kuprinė", Price = 39.90m, Description = "Erdvi kuprinė kasdieniam naudojimui", ImageUrl = "/images/backpack.jpg", Category = "Aksesuarai" },
    new Product { Name = "Šalikas", Price = 17.90m, Description = "Minkštas vilnos šalikas šaltoms dienoms", ImageUrl = "/images/scarf.jpg", Category = "Aksesuarai" },
    new Product { Name = "Odinė piniginė", Price = 29.90m, Description = "Kompaktiška natūralios odos piniginė su kortelių skyreliais", ImageUrl = "/images/wallet.jpg", Category = "Aksesuarai" },
    new Product { Name = "Sportiniai batai", Price = 54.00m, Description = "Patogūs sportiniai batai", ImageUrl = "/images/shoes.jpg", Category = "Avalyne" },
    new Product { Name = "Kedai", Price = 44.90m, Description = "Juodi kasdieniai kedai, tinkantys prie bet kokio aprangos stiliaus", ImageUrl = "/images/shoes2.jpg", Category = "Avalyne" },
    new Product { Name = "Žieminiai batai", Price = 79.90m, Description = "Šilti, vandeniui atsparūs batai su neslystančiu padu", ImageUrl = "/images/boots.jpg", Category = "Avalyne" }
);
        db.SaveChanges();
        

    }
}
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
    }

    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var adminUser = await userManager.FindByEmailAsync("admin@eshop.lt");
    if (adminUser is null)
    {
        adminUser = new IdentityUser
        {
            UserName = "admin@eshop.lt",
            Email = "admin@eshop.lt",
            EmailConfirmed = true
        };
        await userManager.CreateAsync(adminUser, "Admin123!");
    }

    if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
    {
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }
}
app.MapPost("/logout", async (SignInManager<IdentityUser> SignInManager) =>
{
    await SignInManager.SignOutAsync();
    return Results.Redirect("/");
});
app.Run();
