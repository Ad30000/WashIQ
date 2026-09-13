using System.Net.Http.Headers;
using System.Net.Http.Json;
using Smart_X_system.Models;

namespace Smart_X_system.Services
{
    public class AttachmentApiService
    {
        private readonly HttpClient _httpClient;

        public AttachmentApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<SensorAttachment?> UploadAttachmentAsync(
            string deviceId,
            IFormFile file)
        {
            using var content = new MultipartFormDataContent();

            await using var stream = file.OpenReadStream();

            using var fileContent = new StreamContent(stream);

            fileContent.Headers.ContentType =
                new MediaTypeHeaderValue(
                    string.IsNullOrWhiteSpace(file.ContentType)
                        ? "application/octet-stream"
                        : file.ContentType);

            content.Add(
                fileContent,
                "file",
                file.FileName);

            var response = await _httpClient.PostAsync(
                $"api/attachments/{deviceId}",
                content);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content
                .ReadFromJsonAsync<SensorAttachment>();
        }

        public async Task<List<SensorAttachment>> GetAttachmentsAsync(
            string deviceId)
        {
            var response = await _httpClient.GetAsync(
                $"api/attachments/{deviceId}");

            if (!response.IsSuccessStatusCode)
            {
                return new List<SensorAttachment>();
            }

            var attachments = await response.Content
                .ReadFromJsonAsync<List<SensorAttachment>>();

            return attachments ?? new List<SensorAttachment>();
        }

        public async Task<HttpResponseMessage> DownloadAttachmentAsync(
            string deviceId,
            int id)
        {
            return await _httpClient.GetAsync(
                $"api/attachments/{deviceId}/{id}/download");
        }
    }
}