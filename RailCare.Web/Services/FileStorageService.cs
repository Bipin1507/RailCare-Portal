using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using RailCare.Web.Data;
using RailCare.Web.Models.Entities;

namespace RailCare.Web.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly IWebHostEnvironment _env;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<FileStorageService> _logger;

        private readonly string[] _permittedExtensions = { ".jpg", ".jpeg", ".png" };
        private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB

        public FileStorageService(
            IWebHostEnvironment env,
            ApplicationDbContext context,
            ILogger<FileStorageService> logger)
        {
            _env = env;
            _context = context;
            _logger = logger;
        }

        public bool ValidateImage(IFormFile file, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (file == null || file.Length == 0)
            {
                errorMessage = "File is empty.";
                return false;
            }

            if (file.Length > MaxFileSize)
            {
                errorMessage = $"File size ({file.Length / (1024 * 1024)}MB) exceeds the 5MB limit.";
                return false;
            }

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(ext) || !_permittedExtensions.Contains(ext))
            {
                errorMessage = "Only JPG, JPEG, and PNG images are allowed.";
                return false;
            }

            return true;
        }

        public async Task<List<ComplaintImage>> SaveComplaintImagesAsync(int complaintId, IEnumerable<IFormFile> files)
        {
            var result = new List<ComplaintImage>();

            if (files == null) return result;

            var uploadsRoot = Path.Combine(_env.WebRootPath, "uploads", "complaints", complaintId.ToString());
            if (!Directory.Exists(uploadsRoot))
            {
                Directory.CreateDirectory(uploadsRoot);
            }

            foreach (var file in files)
            {
                if (!ValidateImage(file, out var error))
                {
                    _logger.LogWarning("File validation failed for {FileName}: {Error}", file.FileName, error);
                    continue;
                }

                var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                var uniqueFileName = $"{Guid.NewGuid():N}{ext}";
                var fullPath = Path.Combine(uploadsRoot, uniqueFileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var relativePath = $"/uploads/complaints/{complaintId}/{uniqueFileName}";

                var complaintImage = new ComplaintImage
                {
                    ComplaintId = complaintId,
                    FilePath = relativePath,
                    FileName = uniqueFileName,
                    OriginalFileName = Path.GetFileName(file.FileName),
                    FileSize = file.Length,
                    ContentType = file.ContentType,
                    UploadedAt = DateTime.UtcNow
                };

                _context.ComplaintImages.Add(complaintImage);
                result.Add(complaintImage);
            }

            if (result.Any())
            {
                await _context.SaveChangesAsync();
            }

            return result;
        }
    }
}
