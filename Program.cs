using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ViajaYa.Components;
using ViajaYa.Components.Account;
using ViajaYa.Data;
using ViajaYa.Endpoints;
using ViajaYa.Services;
using BlazorBootstrap;

var builder = WebApplication.CreateBuilder(args);

// Configuracion de QuestPDF
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

// Configuracion de Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider,
    IdentityRevalidatingAuthenticationStateProvider>();

// Configuracion de autenticacion
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
})
.AddIdentityCookies();

// Conexion a SQL Server
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "No se encontro la cadena de conexion 'DefaultConnection'.");

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

var sqliteBuilder = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(connectionString);
var directorioBaseDeDatos = Path.GetDirectoryName(sqliteBuilder.DataSource);
if (!string.IsNullOrEmpty(directorioBaseDeDatos))
{
    Directory.CreateDirectory(directorioBaseDeDatos);
}

builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Registro de servicios
builder.Services.AddScoped<ViajaYa.Services.Reportes.ReporteService>();
builder.Services.AddScoped<AgenteService>();
builder.Services.AddScoped<AerolineaService>();
builder.Services.AddScoped<DestinoService>();
builder.Services.AddScoped<ClienteService>();
builder.Services.AddScoped<VueloService>();
builder.Services.AddScoped<HotelService>();
builder.Services.AddScoped<ReservaVueloService>();
builder.Services.AddScoped<ReservaHotelService>();

builder.Services.AddBlazorBootstrap();

// Configuracion de Identity
builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddSignInManager()
.AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>,
    IdentityNoOpEmailSender>();

var app = builder.Build();

// Configuracion del pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true);

app.UseHttpsRedirection();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Endpoints de Identity
app.MapAdditionalIdentityEndpoints();

// Endpoints de reportes
app.MapReportesEndpoints();

// Migraciones y creacion de roles
using (var scope = app.Services.CreateScope())
{
    var dbContextFactory = scope.ServiceProvider
        .GetRequiredService<IDbContextFactory<ApplicationDbContext>>();

    using var context = await dbContextFactory.CreateDbContextAsync();

    await context.Database.MigrateAsync();

    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<ApplicationUser>>();

    string[] roles = { "Administrador", "Cliente" };

    foreach (var rol in roles)
    {
        if (!await roleManager.RoleExistsAsync(rol))
        {
            await roleManager.CreateAsync(new IdentityRole(rol));
        }
    }

    // Crear administrador inicial si no existe uno
    var usuariosAdministradores =
        await userManager.GetUsersInRoleAsync("Administrador");

    if (!usuariosAdministradores.Any())
    {
        var adminEmail = app.Configuration["AdminSeed:Email"];
        var adminPassword = app.Configuration["AdminSeed:Password"];

        if (!string.IsNullOrWhiteSpace(adminEmail) &&
            !string.IsNullOrWhiteSpace(adminPassword))
        {
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser is null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var resultado = await userManager.CreateAsync(
                    adminUser,
                    adminPassword);

                if (!resultado.Succeeded)
                {
                    throw new InvalidOperationException(
                        "No se pudo crear el administrador inicial: " +
                        string.Join("; ", resultado.Errors.Select(e => e.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(
                adminUser,
                "Administrador"))
            {
                await userManager.AddToRoleAsync(
                    adminUser,
                    "Administrador");
            }
        }
        else
        {
            app.Logger.LogWarning(
                "No hay ningun Administrador y no se configuro " +
                "AdminSeed:Email/AdminSeed:Password. " +
                "Se omite la creacion automatica.");
        }
    }
}

app.Run();
