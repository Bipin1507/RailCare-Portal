using Microsoft.EntityFrameworkCore;
using RailCare.Web.Data;
using RailCare.Web.Models.Entities;
using RailCare.Web.Models.Enums;
using RailCare.Web.ViewModels;

namespace RailCare.Web.Services
{
    public class ComplaintService : IComplaintService
    {
        private readonly ApplicationDbContext _context;
        private readonly INotificationService _notificationService;
        private readonly IFileStorageService _fileStorageService;

        public ComplaintService(
            ApplicationDbContext context,
            INotificationService notificationService,
            IFileStorageService fileStorageService)
        {
            _context = context;
            _notificationService = notificationService;
            _fileStorageService = fileStorageService;
        }

        public async Task<string> GenerateComplaintNumberAsync()
        {
            var yearMonth = DateTime.UtcNow.ToString("yyyyMM");
            var prefix = $"RC-{yearMonth}-";

            // Count existing complaints for this month
            var count = await _context.Complaints
                .CountAsync(c => c.ComplaintNumber.StartsWith(prefix));

            var randomSuffix = new Random().Next(100, 999);
            var sequence = count + 1;
            var complaintNumber = $"{prefix}{sequence:D3}{randomSuffix}";

            // Ensure uniqueness
            while (await _context.Complaints.AnyAsync(c => c.ComplaintNumber == complaintNumber))
            {
                randomSuffix = new Random().Next(100, 999);
                sequence++;
                complaintNumber = $"{prefix}{sequence:D3}{randomSuffix}";
            }

            return complaintNumber;
        }

        public async Task<Complaint> CreateComplaintAsync(CreateComplaintViewModel model, string passengerId)
        {
            var complaintNumber = await GenerateComplaintNumberAsync();

            var complaint = new Complaint
            {
                ComplaintNumber = complaintNumber,
                PassengerId = passengerId,
                TrainNumber = model.TrainNumber.Trim(),
                TrainName = model.TrainName.Trim(),
                JourneyDate = model.JourneyDate,
                BoardingStation = model.BoardingStation.Trim(),
                DestinationStation = model.DestinationStation.Trim(),
                CoachNumber = model.CoachNumber.Trim().ToUpperInvariant(),
                SeatBerthNumber = model.SeatBerthNumber.Trim(),
                PnrNumber = string.IsNullOrWhiteSpace(model.PnrNumber) ? null : model.PnrNumber.Trim(),
                CategoryId = model.CategoryId,
                Description = model.Description.Trim(),
                Priority = model.Priority,
                Status = ComplaintStatus.Submitted,
                CreatedAt = DateTime.UtcNow
            };

            _context.Complaints.Add(complaint);
            await _context.SaveChangesAsync();

            // Add Initial Status History
            var passenger = await _context.Users.FindAsync(passengerId);
            var history = new ComplaintStatusHistory
            {
                ComplaintId = complaint.Id,
                OldStatus = null,
                NewStatus = ComplaintStatus.Submitted,
                ChangedById = passengerId,
                ChangedByName = passenger?.FullName ?? "Passenger",
                ChangedByRole = "Passenger",
                Remarks = "Complaint registered successfully via RailCare assistance portal.",
                ChangedAt = DateTime.UtcNow
            };
            _context.ComplaintStatusHistories.Add(history);
            await _context.SaveChangesAsync();

            // Handle uploaded images if any
            if (model.Images != null && model.Images.Any())
            {
                await _fileStorageService.SaveComplaintImagesAsync(complaint.Id, model.Images);
            }

            // Send In-App Notification
            await _notificationService.CreateNotificationAsync(
                passengerId,
                "Complaint Registered",
                $"Your complaint for Train {complaint.TrainNumber} (Coach {complaint.CoachNumber}) was lodged with ID: {complaint.ComplaintNumber}.",
                complaint.Id,
                "Registration"
            );

            return complaint;
        }

        public async Task<Complaint?> GetComplaintByIdAsync(int id)
        {
            return await _context.Complaints
                .Include(c => c.Passenger)
                .Include(c => c.Category)
                .Include(c => c.CurrentAssignedStaff)
                    .ThenInclude(s => s!.User)
                .Include(c => c.Images)
                .Include(c => c.StatusHistories.OrderByDescending(h => h.ChangedAt))
                .Include(c => c.Assignments.OrderByDescending(a => a.AssignedAt))
                    .ThenInclude(a => a.Staff)
                        .ThenInclude(s => s.User)
                .Include(c => c.Feedbacks)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Complaint?> GetComplaintByNumberAsync(string complaintNumber)
        {
            if (string.IsNullOrWhiteSpace(complaintNumber)) return null;

            var normalized = complaintNumber.Trim();
            return await _context.Complaints
                .Include(c => c.Passenger)
                .Include(c => c.Category)
                .Include(c => c.CurrentAssignedStaff)
                    .ThenInclude(s => s!.User)
                .Include(c => c.Images)
                .Include(c => c.StatusHistories.OrderByDescending(h => h.ChangedAt))
                .Include(c => c.Assignments.OrderByDescending(a => a.AssignedAt))
                    .ThenInclude(a => a.Staff)
                        .ThenInclude(s => s.User)
                .Include(c => c.Feedbacks)
                .FirstOrDefaultAsync(c => c.ComplaintNumber.ToLower() == normalized.ToLower());
        }

        public async Task<List<ComplaintItemViewModel>> GetPassengerComplaintsAsync(string passengerId, ComplaintStatus? status = null, string? search = null)
        {
            var query = _context.Complaints
                .Where(c => c.PassengerId == passengerId)
                .Include(c => c.Category)
                .Include(c => c.CurrentAssignedStaff)
                    .ThenInclude(s => s!.User)
                .Include(c => c.Feedbacks)
                .Include(c => c.Images)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(c => c.Status == status.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(c =>
                    c.ComplaintNumber.ToLower().Contains(term) ||
                    c.TrainNumber.Contains(term) ||
                    c.TrainName.ToLower().Contains(term) ||
                    c.CoachNumber.ToLower().Contains(term) ||
                    c.Category.Name.ToLower().Contains(term));
            }

            return await query
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new ComplaintItemViewModel
                {
                    Id = c.Id,
                    ComplaintNumber = c.ComplaintNumber,
                    TrainNumber = c.TrainNumber,
                    TrainName = c.TrainName,
                    CoachNumber = c.CoachNumber,
                    SeatBerthNumber = c.SeatBerthNumber,
                    CategoryName = c.Category.Name,
                    CategoryIcon = c.Category.IconClass,
                    Priority = c.Priority,
                    Status = c.Status,
                    CreatedAt = c.CreatedAt,
                    ResolvedAt = c.ResolvedAt,
                    PassengerName = c.Passenger.FullName,
                    AssignedStaffName = c.CurrentAssignedStaff != null ? c.CurrentAssignedStaff.User.FullName : null,
                    HasFeedback = c.Feedbacks.Any(),
                    Rating = c.Feedbacks.Select(f => (int?)f.Rating).FirstOrDefault(),
                    ImageCount = c.Images.Count
                })
                .ToListAsync();
        }

        public async Task<List<ComplaintItemViewModel>> GetAllComplaintsAsync(ComplaintStatus? status = null, ComplaintPriority? priority = null, int? categoryId = null, string? search = null)
        {
            var query = _context.Complaints
                .Include(c => c.Passenger)
                .Include(c => c.Category)
                .Include(c => c.CurrentAssignedStaff)
                    .ThenInclude(s => s!.User)
                .Include(c => c.Feedbacks)
                .Include(c => c.Images)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(c => c.Status == status.Value);
            }

            if (priority.HasValue)
            {
                query = query.Where(c => c.Priority == priority.Value);
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(c => c.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(c =>
                    c.ComplaintNumber.ToLower().Contains(term) ||
                    c.TrainNumber.Contains(term) ||
                    c.TrainName.ToLower().Contains(term) ||
                    c.CoachNumber.ToLower().Contains(term) ||
                    c.Passenger.FullName.ToLower().Contains(term) ||
                    c.Passenger.Email!.ToLower().Contains(term) ||
                    c.Category.Name.ToLower().Contains(term));
            }

            return await query
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new ComplaintItemViewModel
                {
                    Id = c.Id,
                    ComplaintNumber = c.ComplaintNumber,
                    TrainNumber = c.TrainNumber,
                    TrainName = c.TrainName,
                    CoachNumber = c.CoachNumber,
                    SeatBerthNumber = c.SeatBerthNumber,
                    CategoryName = c.Category.Name,
                    CategoryIcon = c.Category.IconClass,
                    Priority = c.Priority,
                    Status = c.Status,
                    CreatedAt = c.CreatedAt,
                    ResolvedAt = c.ResolvedAt,
                    PassengerName = c.Passenger.FullName,
                    AssignedStaffName = c.CurrentAssignedStaff != null ? c.CurrentAssignedStaff.User.FullName : null,
                    HasFeedback = c.Feedbacks.Any(),
                    Rating = c.Feedbacks.Select(f => (int?)f.Rating).FirstOrDefault(),
                    ImageCount = c.Images.Count
                })
                .ToListAsync();
        }

        public async Task<List<ComplaintItemViewModel>> GetStaffAssignedComplaintsAsync(int staffId, ComplaintStatus? status = null)
        {
            var query = _context.Complaints
                .Where(c => c.CurrentAssignedStaffId == staffId)
                .Include(c => c.Passenger)
                .Include(c => c.Category)
                .Include(c => c.Feedbacks)
                .Include(c => c.Images)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(c => c.Status == status.Value);
            }

            return await query
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new ComplaintItemViewModel
                {
                    Id = c.Id,
                    ComplaintNumber = c.ComplaintNumber,
                    TrainNumber = c.TrainNumber,
                    TrainName = c.TrainName,
                    CoachNumber = c.CoachNumber,
                    SeatBerthNumber = c.SeatBerthNumber,
                    CategoryName = c.Category.Name,
                    CategoryIcon = c.Category.IconClass,
                    Priority = c.Priority,
                    Status = c.Status,
                    CreatedAt = c.CreatedAt,
                    ResolvedAt = c.ResolvedAt,
                    PassengerName = c.Passenger.FullName,
                    AssignedStaffName = null,
                    HasFeedback = c.Feedbacks.Any(),
                    Rating = c.Feedbacks.Select(f => (int?)f.Rating).FirstOrDefault(),
                    ImageCount = c.Images.Count
                })
                .ToListAsync();
        }

        public async Task<bool> UpdateStatusAsync(int complaintId, ComplaintStatus newStatus, string changedById, string changedByName, string changedByRole, string remarks, string? rejectionReason = null)
        {
            var complaint = await _context.Complaints
                .Include(c => c.Passenger)
                .FirstOrDefaultAsync(c => c.Id == complaintId);

            if (complaint == null) return false;

            var oldStatus = complaint.Status;
            complaint.Status = newStatus;
            complaint.UpdatedAt = DateTime.UtcNow;

            if (newStatus == ComplaintStatus.Resolved || newStatus == ComplaintStatus.Closed)
            {
                complaint.ResolvedAt = DateTime.UtcNow;
            }
            if (newStatus == ComplaintStatus.Rejected && !string.IsNullOrWhiteSpace(rejectionReason))
            {
                complaint.RejectionReason = rejectionReason;
            }

            var history = new ComplaintStatusHistory
            {
                ComplaintId = complaint.Id,
                OldStatus = oldStatus,
                NewStatus = newStatus,
                ChangedById = changedById,
                ChangedByName = changedByName,
                ChangedByRole = changedByRole,
                Remarks = remarks,
                ChangedAt = DateTime.UtcNow
            };

            _context.ComplaintStatusHistories.Add(history);
            await _context.SaveChangesAsync();

            // Notify Passenger
            var statusLabel = newStatus switch
            {
                ComplaintStatus.UnderReview => "Under Review",
                ComplaintStatus.AssignedToStaff => "Assigned to Railway Staff",
                ComplaintStatus.InProgress => "In Progress",
                ComplaintStatus.Resolved => "Resolved",
                ComplaintStatus.Closed => "Closed",
                ComplaintStatus.Rejected => "Rejected",
                _ => newStatus.ToString()
            };

            var message = $"Your complaint #{complaint.ComplaintNumber} is now marked as {statusLabel}. Remarks: {remarks}";
            await _notificationService.CreateNotificationAsync(
                complaint.PassengerId,
                $"Complaint Status: {statusLabel}",
                message,
                complaint.Id,
                "StatusUpdate"
            );

            return true;
        }

        public async Task<bool> AssignToStaffAsync(int complaintId, int staffId, string assignedById, string assignedByName, string? instructions)
        {
            var complaint = await _context.Complaints
                .Include(c => c.Passenger)
                .FirstOrDefaultAsync(c => c.Id == complaintId);

            var staff = await _context.RailwayStaff
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.Id == staffId);

            if (complaint == null || staff == null) return false;

            // Mark previous active assignments as inactive
            var oldAssignments = await _context.ComplaintAssignments
                .Where(a => a.ComplaintId == complaintId && a.IsActive)
                .ToListAsync();

            foreach (var old in oldAssignments)
            {
                old.IsActive = false;
                old.CompletedAt = DateTime.UtcNow;
            }

            // Create new assignment
            var assignment = new ComplaintAssignment
            {
                ComplaintId = complaintId,
                StaffId = staffId,
                AssignedAt = DateTime.UtcNow,
                AssignedById = assignedById,
                AssignedByName = assignedByName,
                Instructions = instructions,
                IsActive = true
            };
            _context.ComplaintAssignments.Add(assignment);

            complaint.CurrentAssignedStaffId = staffId;
            var oldStatus = complaint.Status;
            complaint.Status = ComplaintStatus.AssignedToStaff;
            complaint.UpdatedAt = DateTime.UtcNow;

            var history = new ComplaintStatusHistory
            {
                ComplaintId = complaint.Id,
                OldStatus = oldStatus,
                NewStatus = ComplaintStatus.AssignedToStaff,
                ChangedById = assignedById,
                ChangedByName = assignedByName,
                ChangedByRole = "Administrator",
                Remarks = $"Assigned to {staff.User.FullName} ({staff.Department}). Instructions: {instructions ?? "None"}",
                ChangedAt = DateTime.UtcNow
            };
            _context.ComplaintStatusHistories.Add(history);

            await _context.SaveChangesAsync();

            // Notify Staff Member
            await _notificationService.CreateNotificationAsync(
                staff.UserId,
                "New Complaint Assigned",
                $"Complaint #{complaint.ComplaintNumber} on Train {complaint.TrainNumber} (Coach {complaint.CoachNumber}) has been assigned to you.",
                complaint.Id,
                "Assignment"
            );

            // Notify Passenger
            await _notificationService.CreateNotificationAsync(
                complaint.PassengerId,
                "Staff Assigned",
                $"Complaint #{complaint.ComplaintNumber} assigned to {staff.User.FullName} ({staff.Department}). Resolution will commence shortly.",
                complaint.Id,
                "Assignment"
            );

            return true;
        }

        public async Task<bool> UpdatePriorityAsync(int complaintId, ComplaintPriority newPriority, string changedByName)
        {
            var complaint = await _context.Complaints.FindAsync(complaintId);
            if (complaint == null) return false;

            var oldPriority = complaint.Priority;
            complaint.Priority = newPriority;
            complaint.UpdatedAt = DateTime.UtcNow;

            var history = new ComplaintStatusHistory
            {
                ComplaintId = complaint.Id,
                OldStatus = complaint.Status,
                NewStatus = complaint.Status,
                ChangedByName = changedByName,
                ChangedByRole = "Administrator",
                Remarks = $"Priority updated from {oldPriority} to {newPriority}.",
                ChangedAt = DateTime.UtcNow
            };
            _context.ComplaintStatusHistories.Add(history);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SubmitFeedbackAsync(int complaintId, string passengerId, int rating, string comments)
        {
            var complaint = await _context.Complaints
                .Include(c => c.CurrentAssignedStaff)
                .FirstOrDefaultAsync(c => c.Id == complaintId && c.PassengerId == passengerId);

            if (complaint == null) return false;

            // Check if feedback already submitted
            var existing = await _context.Feedbacks.FirstOrDefaultAsync(f => f.ComplaintId == complaintId);
            if (existing != null)
            {
                existing.Rating = rating;
                existing.Comments = comments;
                existing.SubmittedAt = DateTime.UtcNow;
            }
            else
            {
                var feedback = new Feedback
                {
                    ComplaintId = complaintId,
                    PassengerId = passengerId,
                    Rating = rating,
                    Comments = comments,
                    SubmittedAt = DateTime.UtcNow
                };
                _context.Feedbacks.Add(feedback);
            }

            await _context.SaveChangesAsync();

            // Notify Staff if assigned
            if (complaint.CurrentAssignedStaff != null)
            {
                await _notificationService.CreateNotificationAsync(
                    complaint.CurrentAssignedStaff.UserId,
                    "Passenger Feedback Received",
                    $"Passenger rated complaint #{complaint.ComplaintNumber}: {rating} stars.",
                    complaint.Id,
                    "Feedback"
                );
            }

            return true;
        }

        public async Task<List<ComplaintCategory>> GetActiveCategoriesAsync()
        {
            return await _context.ComplaintCategories
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<List<RailwayStaff>> GetAvailableStaffAsync()
        {
            return await _context.RailwayStaff
                .Include(s => s.User)
                .Where(s => s.IsAvailable && s.User.IsActive)
                .OrderBy(s => s.Department)
                .ThenBy(s => s.User.FullName)
                .ToListAsync();
        }
    }
}
