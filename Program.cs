using dbModels = iyg_backend.Models.db;
using inputModels = iyg_backend.Models.input;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

var conString = builder.Configuration.GetConnectionString("IyGDB");

builder.Services.AddDbContextFactory<dbModels.IyGdbContext>(options =>
    options.UseSqlServer(conString)
);

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "AuthToken";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.ExpireTimeSpan = TimeSpan.FromDays(1);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.UsePathBase("/api");

// -------------------------
// AUTH
// -------------------------

app.MapPut("/auth/signup", async (inputModels.User body, IDbContextFactory<dbModels.IyGdbContext> dbFactory) => {
    if (body.name is null)
        return Results.BadRequest();

    using var db = dbFactory.CreateDbContext();

    dbModels.User? usuario = db.Users.FirstOrDefault(x => x.UserName.ToLower().Equals(body.username.ToLower()));
    if (usuario is not null)
        return Results.Conflict(usuario.UserId);

    usuario = new()
    {
        Name = body.name,
        UserName = body.username.ToLower(),
        Password = SHA256.HashData(Encoding.UTF8.GetBytes(body.password))
    };

    db.Users.Add(usuario);
    await db.SaveChangesAsync();

    return Results.Created();
}).AllowAnonymous();

app.MapPost("/auth/login", async (HttpContext context, inputModels.User body, IDbContextFactory<dbModels.IyGdbContext> dbFactory) =>
{
    var password = SHA256.HashData(Encoding.UTF8.GetBytes(body.password));

    using var db = dbFactory.CreateDbContext();
    dbModels.User? usuario = db.Users.FirstOrDefault(x =>
        x.UserName.ToLower().Equals(body.username.ToLower()) &&
        x.Password.Equals(password)
    );

    if (usuario is null)
        return Results.Unauthorized();

    var claims = new List<Claim>{ new(ClaimTypes.NameIdentifier, body.username) };
    if (body.name is not null)
        claims.Add(new(ClaimTypes.Name, body.name));

    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

    await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);

    return Results.Ok();
}).AllowAnonymous();

app.MapPost("/auth/logout", async (HttpContext context) =>
{
    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

    return Results.Ok();
}).RequireAuthorization();


// -------------------------
// Externals
// -------------------------

app.MapPut("/externals/insert", async (dbModels.TTercero body, IDbContextFactory<dbModels.IyGdbContext> dbFactory) => {
    using var db = dbFactory.CreateDbContext();

    dbModels.TTercero? tercero = db.TTerceros.FirstOrDefault(x => x.IdTercero.ToLower().Equals(body.IdTercero.ToLower()));
    if (tercero is not null)
        return Results.Conflict(tercero.IdTercero);

    db.TTerceros.Add(body);
    await db.SaveChangesAsync();

    return Results.Created();
}).RequireAuthorization();

app.MapPut("/externals/update", async (dbModels.TTercero body, IDbContextFactory<dbModels.IyGdbContext> dbFactory) => {
    using var db = dbFactory.CreateDbContext();

    dbModels.TTercero? tercero = db.TTerceros.FirstOrDefault(x => x.IdTercero.ToLower().Equals(body.IdTercero.ToLower()));
    if (tercero is not null)
        return Results.Conflict(tercero.IdTercero);

    db.TTerceros.Add(body);
    await db.SaveChangesAsync();

    return Results.Created();
}).RequireAuthorization();


app.Run();
