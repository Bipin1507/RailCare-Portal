using RailCare.Web.Models.Entities;
using RailCare.Web.Models.Enums;
using RailCare.Web.ViewModels;

namespace RailCare.Web.Services
{
    public interface IComplaintService
    {
        Task<string> GenerateComplaintNumberAsync();
        Task<Complaint> CreateComplaintAsync(CreateComplaintViewModel model, string passengerId);
        Task<Complaint?> GetComplaintByIdAsync(int id);
        Task<Complaint?> GetComplaintByNumberAsync(string complaintNumber);
        Task<List<ComplaintItemViewModel>> GetPassengerComplaintsAsync(string passengerId, ComplaintStatus? status = null, string? search = null);
        Task<List<ComplaintItemViewModel>> GetAllComplaintsAsync(ComplaintStatus? status = null, ComplaintPriority? priority = null, int? categoryId = null, string? search = null);
        Task<List<ComplaintItemViewModel>> GetStaffAssignedComplaintsAsync(int staffId, ComplaintStatus? status = null);
        Task<bool> UpdateStatusAsync(int complaintId, ComplaintStatus newStatus, string changedById, string changedByName, string changedByRole, string remarks, string? rejectionReason = null);
        Task<bool> AssignToStaffAsync(int complaintId, int staffId, string assignedById, string assignedByName, string? instructions);
        Task<bool> UpdatePriorityAsync(int complaintId, ComplaintPriority newPriority, string changedByName);
        Task<bool> SubmitFeedbackAsync(int complaintId, string passengerId, int rating, string comments);
        Task<List<ComplaintCategory>> GetActiveCategoriesAsync();
        Task<List<RailwayStaff>> GetAvailableStaffAsync();
    }
}
