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
        public async Task<object> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                throw new WebApiException(HttpStatusCode.BadRequest, "上传文件不能为空");
            }

            // 生成唯一文件名
            var extension = Path.GetExtension(file.FileName);
            var fileName = $"{Guid.NewGuid():N}{extension}";

            // uploads 目录路径
            var uploadsPath = Path.Combine(_env.WebRootPath ?? _env.ContentRootPath, "uploads");

            // 目录不存在则创建
            if (!Directory.Exists(uploadsPath))
            {
                Directory.CreateDirectory(uploadsPath);
            }

            var filePath = Path.Combine(uploadsPath, fileName);

            // 保存文件
            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            // 返回文件访问 URL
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
        public async Task<IActionResult> Download(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new WebApiException(HttpStatusCode.BadRequest, "文件名称不能为空");
            }

            var uploadsPath = Path.Combine(_env.WebRootPath ?? _env.ContentRootPath, "uploads");
            var filePath = Path.Combine(uploadsPath, fileName);

            // 检查文件是否存在
            if (!File.Exists(filePath))
            {
                throw new WebApiException(HttpStatusCode.NotFound, "文件不存在");
            }

            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            var contentType = "application/octet-stream";

            // 尝试根据扩展名获取 MIME 类型
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            contentType = extension switch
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

            return new FileStreamResult(stream, contentType)
            {
                FileDownloadName = fileName
            };
        }
    }
}
