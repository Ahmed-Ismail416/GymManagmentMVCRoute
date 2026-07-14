using GymManagement.PL.Cmmon;
using GymManagement.PL.Services.Interfaces;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.PL.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private readonly long _maxSize = 5 * 1024 * 1024; // 10 MB
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".pdf" };
        public AttachmentService(ILogger<AttachmentService> logger,IHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }

        public ILogger _logger { get; }
        public IHostEnvironment _env { get; }

        public (Stream stream, string contentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName)) return null;
            var fullPath = Path.Combine(_env.ContentRootPath, folderName, fileName);
            if (!File.Exists(fullPath)) return null;

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
            var extension = Path.GetExtension(fullPath).ToLower();
            var contentType = extension switch
            {
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                _ => "application/octet-stream" // Binary Data
            };
            return (stream, contentType);
        }
      
        public async Task<Result<string?>> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream == null || !fileStream.CanRead) return Result<string?>.Fail("Invalid file stream.");
            if (fileStream.Length == 0) return Result<string?>.Fail("File is empty.");

            if (fileStream.Length > _maxSize)
            {
                // Handle file too large (optional: return error)
                return Result<string?>.Fail("File is too large.");
            }

            var extension = Path.GetExtension(fileName)?.ToLower();
            if (string.IsNullOrWhiteSpace(extension) || !_allowedExtensions.Contains(extension))
            {
                // Handle invalid extension (optional: return error)
                return Result<string?>.Fail("Invalid file extension.");
            }

            var uploadsFolder = Path.Combine(_env.ContentRootPath, folderName);
            Directory.CreateDirectory(uploadsFolder);
            // D:\Cycle 45 .Net\08 MVC\Group 01\Session 06\Project\GymManagementSystem\MembersPhoto\

            var storedFileName = $"{Guid.NewGuid()}{fileName}";
            var filePath = Path.Combine(uploadsFolder, storedFileName);
            // D:\Cycle 45 .Net\08 MVC\Group 01\Session 06\Project\GymManagementSystem\MembersPhoto\Test.png

            using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            await fileStream.CopyToAsync(fs, ct);
            
            return Result<string?>.Ok(storedFileName);
        }

        public async Task<Result<bool>> DeleteAsync(string fileName, string folderName, CancellationToken ct)
        {
            var fullPath = Path.Combine(_env.ContentRootPath, folderName, fileName);

            try
            {
                if (!File.Exists(fullPath)) return Result<bool>.Fail("File not found.");

                File.Delete(fullPath);
                return Result<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed To Delete Attachment {fileName}");
                return Result<bool>.Fail("Failed to delete the attachment.");
            }
        }
    }
}
