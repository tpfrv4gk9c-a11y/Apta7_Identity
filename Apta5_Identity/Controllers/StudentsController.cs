using Apta5_Identity.Data;
using Apta5_Identity.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Apta5_Identity.Controllers
{
    [Authorize]
    public class StudentsController : Controller
    {
        private const int PageSize = 5;
        private const long MaxFileSize = 2 * 1024 * 1024;
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png"];

        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public StudentsController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<IActionResult> Index(string? searchString, int pageNumber = 1)
        {
            searchString = searchString?.Trim() ?? string.Empty;
            pageNumber = Math.Max(pageNumber, 1);

            var query = _context.Students.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                query = query.Where(student =>
                    student.FirstName.Contains(searchString) ||
                    student.LastName.Contains(searchString) ||
                    student.Specialty.Contains(searchString));
            }

            var totalStudents = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalStudents / (double)PageSize);
            pageNumber = totalPages == 0 ? 1 : Math.Min(pageNumber, totalPages);

            var students = await query
                .OrderBy(student => student.LastName)
                .ThenBy(student => student.FirstName)
                .Skip((pageNumber - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            return View(new StudentListViewModel
            {
                Students = students,
                PageNumber = pageNumber,
                TotalPages = totalPages,
                SearchString = searchString
            });
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
            return student == null ? NotFound() : View(student);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student, IFormFile? profileImage)
        {
            if (!TryValidateProfileImage(profileImage))
            {
                ModelState.Remove(nameof(student.ProfileImagePath));
            }

            if (!ModelState.IsValid)
            {
                return View(student);
            }

            student.ProfileImagePath = await SaveProfileImageAsync(profileImage);
            _context.Add(student);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students.FindAsync(id);
            return student == null ? NotFound() : View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student student, IFormFile? profileImage)
        {
            if (id != student.Id)
            {
                return NotFound();
            }

            if (!TryValidateProfileImage(profileImage))
            {
                ModelState.Remove(nameof(student.ProfileImagePath));
            }

            if (!ModelState.IsValid)
            {
                return View(student);
            }

            var existingStudent = await _context.Students.FindAsync(id);
            if (existingStudent == null)
            {
                return NotFound();
            }

            existingStudent.FirstName = student.FirstName;
            existingStudent.LastName = student.LastName;
            existingStudent.Specialty = student.Specialty;

            if (profileImage != null)
            {
                DeleteProfileImage(existingStudent.ProfileImagePath);
                existingStudent.ProfileImagePath = await SaveProfileImageAsync(profileImage);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
            return student == null ? NotFound() : View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                DeleteProfileImage(student.ProfileImagePath);
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool TryValidateProfileImage(IFormFile? profileImage)
        {
            if (profileImage == null || profileImage.Length == 0)
            {
                return true;
            }

            var extension = Path.GetExtension(profileImage.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("profileImage", "Тек .jpg, .jpeg немесе .png файлдарына рұқсат етіледі.");
                return false;
            }

            if (profileImage.Length > MaxFileSize)
            {
                ModelState.AddModelError("profileImage", "Файл өлшемі 2 МБ-тан аспауы керек.");
                return false;
            }

            // --- Файлдың нақты мазмұнын тексеру (Magic Bytes) ---
            using (var stream = profileImage.OpenReadStream())
            {
                var header = new byte[8];
                stream.ReadExactly(header);

                bool isJpeg = header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
                bool isPng = header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47;

                if (!isJpeg && !isPng)
                {
                    ModelState.AddModelError("profileImage", "Файлдың мазмұны жарамды сурет емес (тек нақты JPEG немесе PNG рұқсат етіледі).");
                    return false;
                }
            }

            return true;
        }

        private async Task<string?> SaveProfileImageAsync(IFormFile? profileImage)
        {
            if (profileImage == null || profileImage.Length == 0)
            {
                return null;
            }

            var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsPath);

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(profileImage.FileName).ToLowerInvariant();
            var filePath = Path.Combine(uploadsPath, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await profileImage.CopyToAsync(stream);
            return $"/uploads/{fileName}";
        }

        private void DeleteProfileImage(string? profileImagePath)
        {
            if (string.IsNullOrWhiteSpace(profileImagePath))
            {
                return;
            }

            var fileName = Path.GetFileName(profileImagePath);
            var filePath = Path.Combine(_environment.WebRootPath, "uploads", fileName);
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }
    }
}