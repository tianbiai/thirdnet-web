using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ThirdNet.Core.AspNetCore;

namespace ThirdNet.AdminService.Services
{
    /// <summary>
    /// 通用服务：提供文件上传和下载功能
    /// </summary>
    public class CommonService
    {
        private readonly IWebHostEnvironment _env;

        /// <summary>
        /// 初始化通用服务
        /// </summary>
        /// <param name="env">Web主机环境</param>
        public CommonService(IWebHostEnvironment env)
        {
            _env = env;
        }

        /// <summary>
        /// 上传文件到服务器
        /// </summary>
        /// <param name="file">上传的文件</param>
        /// <returns>文件访问URL</returns>
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp",
            ".pdf", ".txt", ".json", ".xml", ".csv",
            ".xls", ".xlsx", ".doc", ".docx"
        };

        private const long MaxFileSize = 10 * 1024 * 1024; // 10MB

        public async Task<object> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                throw new WebApiException(HttpStatusCode.BadRequest, "上传文件不能为空");
            }

            if (file.Length > MaxFileSize)
            {
                throw new WebApiException(HttpStatusCode.BadRequest, "文件大小不能超过10MB");
            }

            var extension = Path.GetExtension(file.FileName);
            if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
            {
                throw new WebApiException(HttpStatusCode.BadRequest, "不支持的文件类型");
            }

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var uploadsPath = Path.Combine(_env.WebRootPath ?? _env.ContentRootPath, "uploads");
            if (!Directory.Exists(uploadsPath))
            {
                Directory.CreateDirectory(uploadsPath);
            }

            var filePath = Path.Combine(uploadsPath, fileName);
            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return new
            {
                file_name = fileName,
                url = $"/uploads/{fileName}"
            };
        }

        /// <summary>
        /// 从服务器下载文件
        /// </summary>
        /// <param name="fileName">文件名称</param>
        /// <returns>文件流结果</returns>
        public IActionResult Download(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new WebApiException(HttpStatusCode.BadRequest, "文件名称不能为空");
            }

            // 防止路径遍历：只取文件名，去掉任何目录部分
            fileName = Path.GetFileName(fileName);

            var uploadsPath = Path.Combine(_env.WebRootPath ?? _env.ContentRootPath, "uploads");
            var filePath = Path.GetFullPath(Path.Combine(uploadsPath, fileName));

            // 确保解析后的路径仍在 uploads 目录内
            var uploadsFullPath = Path.GetFullPath(uploadsPath);
            if (!filePath.StartsWith(uploadsFullPath, StringComparison.OrdinalIgnoreCase))
            {
                throw new WebApiException(HttpStatusCode.BadRequest, "非法文件路径");
            }

            if (!File.Exists(filePath))
            {
                throw new WebApiException(HttpStatusCode.NotFound, "文件不存在");
            }

            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            var contentType = extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".webp" => "image/webp",
                ".pdf" => "application/pdf",
                ".txt" => "text/plain",
                ".json" => "application/json",
                ".xml" => "application/xml",
                ".csv" => "text/csv",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                _ => "application/octet-stream"
            };

            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return new FileStreamResult(stream, contentType)
            {
                FileDownloadName = fileName
            };
        }
    }
}
