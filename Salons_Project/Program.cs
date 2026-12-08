using Microsoft.Extensions.FileProviders;
using Microsoft.EntityFrameworkCore;
using Salons_Project.Api.Extensions.Core;
using Salons_Project.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServer (builder.Configuration);

var app = builder.Build();

// On a new server: create / update the database tables from the migrations
if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<DataContext>().Database.Migrate();
}

app.UseApplication();

var uploadsPath = System.IO.Path.Combine(Directory.GetCurrentDirectory(), "uploads");
Directory.CreateDirectory(uploadsPath);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),
    RequestPath = "/uploads",
    OnPrepareResponse = ctx =>
        ctx.Context.Response.Headers.CacheControl = "public, max-age=31536000, immutable"
});
app.Run();