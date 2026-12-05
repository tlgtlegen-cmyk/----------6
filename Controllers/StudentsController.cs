using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkiaSharp;
using StudentApp.Data;
using StudentApp.Models;
using StudentApp.ViewModels;

namespace StudentApp.Controllers;

public class StudentsController : Controller
{
    private const int PageSize = 5;
    private const long MaxFileSize = 2 * 1024 * 1024;
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public StudentsController(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? searchString, int pageNumber = 1)
    {
        pageNumber = Math.Max(pageNumber, 1);
        var query = _context.Students.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            searchString = searchString.Trim();
            query = query.Where(s =>
                s.FirstName.Contains(searchString) ||
                s.LastName.Contains(searchString) ||
                s.Specialty.Contains(searchString));
        }

        var totalCount = await query.CountAsync();
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)PageSize);
        if (totalPages > 0) pageNumber = Math.Min(pageNumber, totalPages);

        var students = await query
            .OrderBy(s => s.Id)
            .Skip((pageNumber - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        return View(new StudentIndexViewModel
        {
            Students = students,
            SearchString = searchString ?? string.Empty,
            PageNumber = pageNumber,
            PageSize = PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var student = await _context.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        return student is null ? NotFound() : View(student);
    }

    [HttpGet]
    public IActionResult Create() => View(new Student());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Student student, IFormFile? profileImage)
    {
        if (!await IsEmailAvailableAsync(student.Email))
            ModelState.AddModelError(nameof(Student.Email), "Бұл электрондық пошта бұрын тіркелген.");

        string? savedRelativePath = null;
        if (profileImage is not null)
        {
            var result = await SaveValidatedImageAsync(profileImage);
            if (!result.Success)
                ModelState.AddModelError("profileImage", result.Error!);
            else
                savedRelativePath = result.RelativePath;
        }

        if (!ModelState.IsValid)
        {
            if (savedRelativePath is not null) DeleteImage(savedRelativePath);
            return View(student);
        }

        student.ProfileImagePath = savedRelativePath;
        _context.Add(student);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Студент сәтті тіркелді.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var student = await _context.Students.FindAsync(id);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Student student, IFormFile? profileImage)
    {
        if (id != student.Id) return NotFound();
        var existing = await _context.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        if (existing is null) return NotFound();

        if (!await IsEmailAvailableAsync(student.Email, id))
            ModelState.AddModelError(nameof(Student.Email), "Бұл электрондық пошта бұрын тіркелген.");

        string? newRelativePath = null;
        if (profileImage is not null)
        {
            var result = await SaveValidatedImageAsync(profileImage);
            if (!result.Success)
                ModelState.AddModelError("profileImage", result.Error!);
            else
                newRelativePath = result.RelativePath;
        }

        if (!ModelState.IsValid)
        {
            if (newRelativePath is not null) DeleteImage(newRelativePath);
            student.ProfileImagePath = existing.ProfileImagePath;
            return View(student);
        }

        student.ProfileImagePath = newRelativePath ?? existing.ProfileImagePath;
        _context.Update(student);
        await _context.SaveChangesAsync();
        if (newRelativePath is not null) DeleteImage(existing.ProfileImagePath);

        TempData["SuccessMessage"] = "Студент деректері жаңартылды.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var student = await _context.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student is null) return NotFound();
        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        DeleteImage(student.ProfileImagePath);
        TempData["SuccessMessage"] = "Студент сәтті жойылды.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult ProfileImage(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName) ||
            !string.Equals(fileName, Path.GetFileName(fileName), StringComparison.Ordinal))
            return NotFound();

        var path = Path.Combine(GetUploadDirectory(), fileName);
        if (!System.IO.File.Exists(path)) return NotFound();
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        var contentType = extension is ".jpg" or ".jpeg" ? "image/jpeg" : "image/png";
        return PhysicalFile(path, contentType);
    }

    private async Task<bool> IsEmailAvailableAsync(string email, int? exceptId = null)
    {
        var normalized = email.Trim().ToLower();
        return !await _context.Students.AnyAsync(s =>
            s.Email.ToLower() == normalized &&
            (!exceptId.HasValue || s.Id != exceptId.Value));
    }

    private string GetUploadDirectory() =>
        Path.Combine(_environment.ContentRootPath, "Uploads", "ProfileImages");

    private async Task<(bool Success, string? RelativePath, string? Error)> SaveValidatedImageAsync(IFormFile file)
    {
        if (file.Length == 0)
            return (false, null, "Файл бос болмауы керек.");
        if (file.Length > MaxFileSize)
            return (false, null, "Файл өлшемі 2 МБ-тан аспауы керек.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (extension is not ".jpg" and not ".jpeg" and not ".png")
            return (false, null, "Тек JPG немесе PNG форматындағы файлды жүктеуге болады.");
        if (file.ContentType is not ("image/jpeg" or "image/png"))
            return (false, null, "Файлдың MIME түрі image/jpeg немесе image/png болуы керек.");

        try
        {
            await using var input = new MemoryStream();
            await file.CopyToAsync(input);
            input.Position = 0;

            using var codec = SKCodec.Create(input, out var codecResult);
            if (codec is null || codecResult != SKCodecResult.Success)
                return (false, null, "Файлдың нақты мазмұны JPEG немесе PNG емес.");
            if (codec.EncodedFormat != SKEncodedImageFormat.Jpeg &&
                codec.EncodedFormat != SKEncodedImageFormat.Png)
                return (false, null, "Файлдың нақты мазмұны JPEG немесе PNG емес.");

            using var bitmap = SKBitmap.Decode(codec);
            if (bitmap is null)
                return (false, null, "Жүктелген файл жарамды сурет емес.");
            if (bitmap.Width > 10000 || bitmap.Height > 10000)
                return (false, null, "Суреттің өлшемдері тым үлкен.");

            var isJpeg = codec.EncodedFormat == SKEncodedImageFormat.Jpeg;
            var outputExtension = isJpeg ? ".jpg" : ".png";
            var fileName = $"{Guid.NewGuid()}{outputExtension}";
            var directory = GetUploadDirectory();
            Directory.CreateDirectory(directory);
            var fullPath = Path.Combine(directory, fileName);

            await using var output = System.IO.File.Create(fullPath);
            using var image = isJpeg
                ? bitmap.Encode(SKEncodedImageFormat.Jpeg, 90)
                : bitmap.Encode(SKEncodedImageFormat.Png, 100);
            if (image is null)
                return (false, null, "Суретті қауіпсіз түрде сақтау мүмкін болмады.");
            image.SaveTo(output);

            return (true, $"ProfileImages/{fileName}", null);
        }
        catch (Exception)
        {
            return (false, null, "Суретті тексеру кезінде қате орын алды.");
        }
    }

    private void DeleteImage(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath)) return;
        var fileName = Path.GetFileName(relativePath.Replace('/', '\\'));
        if (string.IsNullOrWhiteSpace(fileName)) return;
        var path = Path.Combine(GetUploadDirectory(), fileName);
        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
    }
}
