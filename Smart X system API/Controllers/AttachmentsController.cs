using Microsoft.AspNetCore.Mvc;
using Smart_X_system_API.Services;

namespace Smart_X_system_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttachmentsController : ControllerBase
    {
        private readonly AttachmentService _attachmentService;

        public AttachmentsController(
            AttachmentService attachmentService)
        {
            _attachmentService = attachmentService;
        }

        [HttpPost("{deviceId}")]
        [RequestSizeLimit(10 * 1024 * 1024)]
        public async Task<IActionResult> UploadAttachment(
            string deviceId,
            IFormFile file)
        {
            if (string.IsNullOrWhiteSpace(deviceId))
            {
                return BadRequest(new
                {
                    message = "Device ID is required."
                });
            }

            if (file == null)
            {
                return BadRequest(new
                {
                    message = "A file must be selected."
                });
            }

            try
            {
                var attachment =
                    await _attachmentService.UploadAsync(
                        deviceId,
                        file);

                return Created(
                    $"api/attachments/{deviceId}",
                    attachment);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpGet("{deviceId}")]
        public IActionResult GetAttachments(
            string deviceId)
        {
            var attachments =
                _attachmentService
                    .GetAttachmentsByDevice(deviceId);

            return Ok(attachments);
        }

        [HttpGet("{deviceId}/{id}/download")]
        public IActionResult DownloadAttachment(
            string deviceId,
            int id)
        {
            var attachment =
                _attachmentService.GetAttachment(id);

            if (attachment == null ||
                !attachment.DeviceId.Equals(
                    deviceId,
                    StringComparison.OrdinalIgnoreCase))
            {
                return NotFound(new
                {
                    message = "Attachment not found."
                });
            }

            var filePath =
                _attachmentService.GetFilePath(id);

            if (filePath == null)
            {
                return NotFound(new
                {
                    message = "The attachment file could not be found."
                });
            }

            return PhysicalFile(
                filePath,
                attachment.ContentType,
                attachment.FileName);
        }
    }
}