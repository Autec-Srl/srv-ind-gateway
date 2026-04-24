using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using myProjectStartCore.Data;
using myProjectStartCore.Models;

namespace myProjectStartCore.AppsCore
{
    public interface IAppDocumentService
    {
        Task<AppDocument> UploadAsync(IFormFile file, int entityTypeID, string entityID, string subFolder = "", string? documentLabel = null);
        Task<(Stream stream, AppDocument doc)> DownloadAsync(int documentID);
        Task<List<AppDocument>> GetListAsync(int entityTypeID, string entityID);
        Task DisableAsync(int documentID);
        Task SetStatusAsync(int documentID, int statusID);
        Task<bool> ScanAsync(Stream fileStream);
    }

    public class AppDocumentService : IAppDocumentService
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;
        private readonly string _appDataPath;

        public AppDocumentService(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
            // Get root path from App table
            _appDataPath = _db.App.FirstOrDefault()?.AppDataPath ?? "";
        }

        public async Task<AppDocument> UploadAsync(IFormFile file, int entityTypeID, string entityID, string subFolder = "", string? documentLabel = null)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("#FILEEMPTY".Translate());

            if (string.IsNullOrEmpty(_appDataPath))
                throw new InvalidOperationException("AppDataPath is not configured in the App table.");

            // 1. Validate File Size
            long maxBytes = _config.GetValue<long>("FileUpload:MaxFileSizeBytes", 10485760); // Default 10MB
            if (file.Length > maxBytes)
                throw new ArgumentException($"File size exceeds the maximum limit of {maxBytes / 1024 / 1024} MB.");

            // 2. Validate Extension
            var allowedExts = _config.GetSection("FileUpload:AllowedExtensions").Get<string[]>() 
                              ?? new[] { ".pdf", ".docx", ".xlsx", ".png", ".jpg", ".jpeg" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExts.Contains(ext))
                throw new ArgumentException($"File extension {ext} is not allowed.");

            // 3. Virus Scan Hook (Read into memory stream to allow scanning and saving)
            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            memoryStream.Position = 0;

            if (!await ScanAsync(memoryStream))
                throw new ArgumentException("File failed security scan.");

            // 4. Save to Disk
            // Ensure folder exists
            string targetFolder = string.IsNullOrEmpty(subFolder) ? _appDataPath : Path.Combine(_appDataPath, subFolder);
            if (!Directory.Exists(targetFolder))
            {
                Directory.CreateDirectory(targetFolder);
            }

            // Generate safe filename
            string storedFileName = Guid.NewGuid().ToString("N") + ext;
            string fullPath = Path.Combine(targetFolder, storedFileName);

            // TODO: AZURE BLOB STUB
            // If using Azure Blob Storage, comment out local disk save and uncomment this:
            // var blobClient = new BlobServiceClient(_config["AzureWebJobsStorage"]);
            // var containerClient = blobClient.GetBlobContainerClient("documents");
            // var blob = containerClient.GetBlobClient($"{subFolder}/{storedFileName}");
            // memoryStream.Position = 0;
            // await blob.UploadAsync(memoryStream, overwrite: true);

            // Local disk save
            memoryStream.Position = 0;
            using (var fileStream = new FileStream(fullPath, FileMode.Create))
            {
                await memoryStream.CopyToAsync(fileStream);
            }

            // 5. Save to Database
            var doc = new AppDocument
            {
                FileName = file.FileName,
                StoredFileName = storedFileName,
                SubFolder = subFolder,
                DocumentLabel = documentLabel,
                DocumentStatusID = 1, // Default to Active
                FileSize = file.Length,
                MimeType = file.ContentType,
                EntityTypeID = entityTypeID,
                EntityID = entityID,
                isEnabled = true
            };

            _db.AppDocument.Add(doc);
            await _db.SaveChangesAsync();

            return doc;
        }

        public async Task<(Stream stream, AppDocument doc)> DownloadAsync(int documentID)
        {
            var doc = await _db.AppDocument.SingleOrDefaultAsync(d => d.DocumentID == documentID && d.isEnabled);
            if (doc == null)
                throw new FileNotFoundException("Document not found or disabled.");

            if (string.IsNullOrEmpty(_appDataPath))
                throw new InvalidOperationException("AppDataPath is not configured.");

            string targetFolder = string.IsNullOrEmpty(doc.SubFolder) ? _appDataPath : Path.Combine(_appDataPath, doc.SubFolder);
            string fullPath = Path.Combine(targetFolder, doc.StoredFileName);

            if (!File.Exists(fullPath))
                throw new FileNotFoundException("File not found on disk.");

            // TODO: AZURE BLOB STUB
            // var blobClient = new BlobServiceClient(_config["AzureWebJobsStorage"]);
            // var containerClient = blobClient.GetBlobContainerClient("documents");
            // var blob = containerClient.GetBlobClient($"{doc.SubFolder}/{doc.StoredFileName}");
            // var downloadInfo = await blob.DownloadAsync();
            // return (downloadInfo.Value.Content, doc);

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return (stream, doc);
        }

        public async Task<List<AppDocument>> GetListAsync(int entityTypeID, string entityID)
        {
            return await _db.AppDocument
                .Include(d => d.DocumentStatus)
                .Where(d => d.EntityTypeID == entityTypeID && d.EntityID == entityID && d.isEnabled)
                .OrderByDescending(d => d.Inserted)
                .ToListAsync();
        }

        public async Task DisableAsync(int documentID)
        {
            var doc = await _db.AppDocument.SingleOrDefaultAsync(d => d.DocumentID == documentID);
            if (doc != null)
            {
                doc.isEnabled = false;
                await _db.SaveChangesAsync();
            }
        }

        public async Task SetStatusAsync(int documentID, int statusID)
        {
            var doc = await _db.AppDocument.SingleOrDefaultAsync(d => d.DocumentID == documentID);
            if (doc != null)
            {
                doc.DocumentStatusID = statusID;
                await _db.SaveChangesAsync();
            }
        }

        public Task<bool> ScanAsync(Stream fileStream)
        {
            // Default implementation always returns true (clean).
            // Swap this out for a real AV scanner (e.g., ClamAV, Azure Defender) if needed.
            return Task.FromResult(true);
        }
    }
}
