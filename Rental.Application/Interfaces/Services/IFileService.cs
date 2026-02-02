using Rental.Application.DTOs.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Application.Interfaces.Services
{
    public interface IFileService
    {
        Task<FileUploadDto> UploadFileAsync(IFormFile file, string folder);
        Task<List<FileUploadDto>> UploadFilesAsync(List<IFormFile> files, string folder);
        Task<bool> DeleteFileAsync(string filePath);
        Task<bool> FileExistsAsync(string filePath);
        string GetFileUrl(string filePath);
    }
}
