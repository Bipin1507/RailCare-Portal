using Microsoft.AspNetCore.Http;
using RailCare.Web.Models.Entities;

namespace RailCare.Web.Services
{
    public interface IFileStorageService
    {
        Task<List<ComplaintImage>> SaveComplaintImagesAsync(int complaintId, IEnumerable<IFormFile> files);
        bool ValidateImage(IFormFile file, out string errorMessage);
    }
}
