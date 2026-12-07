using Microsoft.AspNetCore.Http;

namespace Salons_Project.Application.Features.Procedures;

public static class ProcedureFiles
{
    private const string Folder = "uploads/procedures";

    public static async Task<List<string>> SaveAsync(IEnumerable<IFormFile>? files, CancellationToken ct)
    {
        var saved = new List<string>();
        if (files is null) return saved;

        var dir = Path.Combine(Directory.GetCurrentDirectory(), "uploads", "procedures");
        Directory.CreateDirectory(dir);

        foreach (var file in files)
        {
            if (file is null || file.Length == 0) continue;

            var name = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            await using var stream = new FileStream(Path.Combine(dir, name), FileMode.Create);
            await file.CopyToAsync(stream, ct);
            saved.Add($"/{Folder}/{name}");
        }
        return saved;
    }

    public static void Delete(IEnumerable<string> paths)
    {
        foreach (var p in paths)
        {
            if (string.IsNullOrWhiteSpace(p) || !p.StartsWith($"/{Folder}/")) continue;
            var full = Path.Combine(Directory.GetCurrentDirectory(), p.TrimStart('/'));
            try { if (File.Exists(full)) File.Delete(full); } catch { /* best effort */ }
        }
    }

    public static List<string> CleanMasters(IEnumerable<string>? masters) =>
        (masters ?? Enumerable.Empty<string>())
        .Select(m => m?.Trim() ?? string.Empty)
        .Where(m => m.Length > 0)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();
}