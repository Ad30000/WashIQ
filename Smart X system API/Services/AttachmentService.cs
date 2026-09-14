using Smart_X_system_API.Models;

namespace Smart_X_system_API.Services
{
    public class AttachmentService
    {
        private readonly List<SensorAttachment> _attachments = new();
        private readonly SensorService _sensorService;
        private readonly IWebHostEnvironment _environment;

        // Microsoft,(n.d)
        private readonly string[] _allowedExtensions =
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".pdf",
            ".txt",
            ".log",
            ".csv",
            ".json"
        };

        private const long MaxFileSize = 10 * 1024 * 1024; // 10 MB

        public AttachmentService(
            SensorService sensorService,
            IWebHostEnvironment environment)
        {
            _sensorService = sensorService;
            _environment = environment;
        }

        // Microsoft,(n.d)
        public async Task<SensorAttachment> UploadAsync(
            string deviceId,
            IFormFile file)
        {
            var sensor = _sensorService.GetSensorByDeviceId(deviceId);

            if (sensor == null)
            {
                throw new InvalidOperationException(
                    $"Sensor {deviceId} was not found.");
            }

            if (file == null || file.Length == 0)
            {
                throw new InvalidOperationException(
                    "A file must be selected.");
            }

            if (file.Length > MaxFileSize)
            {
                throw new InvalidOperationException(
                    "The file size cannot exceed 10 MB.");
            }

            var extension =
                Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!_allowedExtensions.Contains(extension))
            {
                throw new InvalidOperationException(
                    "This file type is not supported.");
            }

            var uploadDirectory = Path.Combine(
                _environment.ContentRootPath,
                "wwwroot",
                "uploads",
                "sensors");

            Directory.CreateDirectory(uploadDirectory);

            var storedFileName =
                $"{Guid.NewGuid()}{extension}";

            var filePath = Path.Combine(
                uploadDirectory,
                storedFileName);

            await using var stream =
                new FileStream(
                    filePath,
                    FileMode.Create);

            await file.CopyToAsync(stream);

            var attachment = new SensorAttachment
            {
                Id = _attachments.Count == 0
                    ? 1
                    : _attachments.Max(a => a.Id) + 1,

                DeviceId = deviceId,

                FileName = Path.GetFileName(file.FileName),

                StoredFileName = storedFileName,

                ContentType = string.IsNullOrWhiteSpace(file.ContentType)
                    ? "application/octet-stream"
                    : file.ContentType,

                FileSize = file.Length,

                UploadedAt = DateTime.UtcNow
            };

            _attachments.Add(attachment);

            return attachment;
        }

        // Microsoft,(n.d)
        public List<SensorAttachment> GetAttachmentsByDevice(
            string deviceId)
        {
            return _attachments
                .Where(a => a.DeviceId.Equals(
                    deviceId,
                    StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(a => a.UploadedAt)
                .ToList();
        }

        // Microsoft,(n.d)
        public SensorAttachment? GetAttachment(int id)
        {
            return _attachments.FirstOrDefault(
                a => a.Id == id);
        }

        // Microsoft,(n.d)
        public string? GetFilePath(int id)
        {
            var attachment = GetAttachment(id);

            if (attachment == null)
            {
                return null;
            }

            var uploadDirectory = Path.Combine(
                _environment.ContentRootPath,
                "wwwroot",
                "uploads",
                "sensors");

            var filePath = Path.Combine(
                uploadDirectory,
                attachment.StoredFileName);

            return File.Exists(filePath)
                ? filePath
                : null;
        }
    }
}


//Title: Upload files in ASP.NET Core
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads?view=aspnetcore-10.0&utm_source=chatgpt.com