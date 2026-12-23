var builder = WebApplication.CreateBuilder(args);

string provider = builder.Configuration["Database:Provider"] ?? "Sqlite";
string? connectionString = builder.Configuration.GetConnectionString("IdentityNexus");
MySqlServerVersions.ApplyConfigured(builder.Configuration[MySqlServerVersions.ConfigurationKey]);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    switch (provider)
    {
        case "Sqlite":
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                string path = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "identity.db");
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                connectionString = $"Data Source={path}";
            }

            options.UseSqlite(connectionString);
            break;

        case "SqlServer":
            options.UseSqlServer(RequiredConnection(provider, connectionString));
            break;

        case "Npgsql":
            options.UseNpgsql(RequiredConnection(provider, connectionString));
            break;

        case "MySql":
            options.UseMySql(
                RequiredConnection(provider, connectionString),
                MySqlServerVersions.Resolve(builder.Configuration[MySqlServerVersions.ConfigurationKey]));
            break;

        default:
            throw new InvalidOperationException(
                $"Unknown Database:Provider '{provider}'. Expected Sqlite, SqlServer, Npgsql or MySql.");
    }
});

builder.Services
    .AddIdentity<ApplicationUser, ApplicationRole>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = false;
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/account/login";
    options.AccessDeniedPath = "/account/login";
});

builder.Services.AddRazorPages();
builder.Services.AddIdentityNexus<ApplicationUser, ApplicationRole>(options =>
{
    options.LogoutPath = "/account/logout";
    options.AddUserSection<DepartmentSection>(DemoLanguagePack.Text[DemoLanguagePack.Department], DepartmentSection.ClaimType);
    options.AddRoleSection<DepartmentSection>(DemoLanguagePack.Text[DemoLanguagePack.Department], DepartmentSection.ClaimType);
});

var app = builder.Build();

await DemoData.SeedAsync(app.Services);

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => Results.Redirect("/identity"));
app.MapRazorPages();

app.MapPost("/account/logout", async (SignInManager<ApplicationUser> signIn) =>
{
    await signIn.SignOutAsync();
    return Results.Redirect("/account/login");
}).DisableAntiforgery();

app.MapIdentityNexus().RequireAuthorization();

app.Run();

static string RequiredConnection(string provider, string? connectionString)
{
    return string.IsNullOrWhiteSpace(connectionString)
        ? throw new InvalidOperationException($"ConnectionStrings:IdentityNexus is required for {provider}.")
        : connectionString;
}
