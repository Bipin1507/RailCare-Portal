using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RailCare.Web.Models.Entities;
using RailCare.Web.Models.Enums;

namespace RailCare.Web.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILogger logger)
        {
            try
            {
                // Ensure database created
                await context.Database.EnsureCreatedAsync();

                // 1. Seed Roles
                string[] roles = new[] { "Administrator", "RailwayStaff", "Passenger" };
                foreach (var role in roles)
                {
                    if (!await roleManager.RoleExistsAsync(role))
                    {
                        await roleManager.CreateAsync(new IdentityRole(role));
                    }
                }

                // 2. Seed Categories
                if (!await context.ComplaintCategories.AnyAsync())
                {
                    var categories = new List<ComplaintCategory>
                    {
                        new() { Name = "Toilet Cleaning", Description = "Unclean toilets, foul smell, or sanitation issues in washrooms.", IconClass = "fa-toilet", IsActive = true },
                        new() { Name = "Coach Cleaning", Description = "Dirty floors, dirty vestibules, or coach aisle debris.", IconClass = "fa-broom", IsActive = true },
                        new() { Name = "Dirty Seats", Description = "Stained berths, dusty seat upholstery, or dirty linen/curtains.", IconClass = "fa-couch", IsActive = true },
                        new() { Name = "Dustbin Overflow", Description = "Coach dustbins filled to capacity needing immediate emptying.", IconClass = "fa-trash-alt", IsActive = true },
                        new() { Name = "Water Not Available", Description = "No running water supply in coach lavatories or washbasins.", IconClass = "fa-faucet-drip", IsActive = true },
                        new() { Name = "AC Not Working", Description = "Coach air conditioning malfunction, temperature control or cooling failure.", IconClass = "fa-snowflake", IsActive = true },
                        new() { Name = "Fan Not Working", Description = "Ceiling fan non-functional, slow speed, or noisy fan motor.", IconClass = "fa-fan", IsActive = true },
                        new() { Name = "Lights Not Working", Description = "Reading lights, aisle lighting, or lavatory light failures.", IconClass = "fa-lightbulb", IsActive = true },
                        new() { Name = "Broken Windows", Description = "Cracked window glass, latch mechanism failure, or loose blinds.", IconClass = "fa-window-maximize", IsActive = true },
                        new() { Name = "Plumbing Issues", Description = "Leaking faucets, jammed flush valve, or blocked drainage.", IconClass = "fa-wrench", IsActive = true },
                        new() { Name = "Electrical Issues", Description = "Mobile charging sockets dead, wiring sparks, or switchboards faulty.", IconClass = "fa-bolt", IsActive = true },
                        new() { Name = "Other Maintenance Issues", Description = "Berth chain looseness, sliding door jams, mirror damage or miscellaneous.", IconClass = "fa-triangle-exclamation", IsActive = true }
                    };

                    await context.ComplaintCategories.AddRangeAsync(categories);
                    await context.SaveChangesAsync();
                }

                // 3. Seed Administrator
                var adminEmail = "admin@railcare.gov.in";
                var adminUser = await userManager.FindByEmailAsync(adminEmail);
                if (adminUser == null)
                {
                    adminUser = new ApplicationUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        FullName = "Chief Divisional Operations Admin",
                        EmailConfirmed = true,
                        PhoneNumber = "9820011223",
                        Gender = Gender.Male,
                        CreatedAt = DateTime.UtcNow.AddMonths(-6)
                    };
                    var result = await userManager.CreateAsync(adminUser, "Admin@RailCare2026!");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(adminUser, "Administrator");
                    }
                }

                // 4. Seed Railway Staff Members
                var staffData = new[]
                {
                    new
                    {
                        Email = "staff.rajesh@railcare.gov.in",
                        Name = "Rajesh Sharma",
                        EmpCode = "RS-1001",
                        Dept = "Coach Cleanliness & Housekeeping",
                        Designation = "Senior Housekeeping Supervisor",
                        Zone = "Northern Railway - New Delhi",
                        Phone = "9871100221"
                    },
                    new
                    {
                        Email = "staff.priya@railcare.gov.in",
                        Name = "Priya Verma",
                        EmpCode = "RS-1002",
                        Dept = "Electrical Maintenance",
                        Designation = "Senior Coach Electrical Technician",
                        Zone = "Western Railway - Mumbai Central",
                        Phone = "9820033445"
                    },
                    new
                    {
                        Email = "staff.amit@railcare.gov.in",
                        Name = "Amit Patel",
                        EmpCode = "RS-1003",
                        Dept = "Mechanical & Plumbing",
                        Designation = "Coach Maintenance Engineer",
                        Zone = "Central Railway - Pune Jn",
                        Phone = "9867055667"
                    }
                };

                var createdStaffList = new List<RailwayStaff>();

                foreach (var s in staffData)
                {
                    var staffUser = await userManager.FindByEmailAsync(s.Email);
                    if (staffUser == null)
                    {
                        staffUser = new ApplicationUser
                        {
                            UserName = s.Email,
                            Email = s.Email,
                            FullName = s.Name,
                            EmailConfirmed = true,
                            PhoneNumber = s.Phone,
                            Gender = Gender.Male,
                            CreatedAt = DateTime.UtcNow.AddMonths(-4)
                        };
                        var res = await userManager.CreateAsync(staffUser, "Staff@RailCare2026!");
                        if (res.Succeeded)
                        {
                            await userManager.AddToRoleAsync(staffUser, "RailwayStaff");

                            var staffProfile = new RailwayStaff
                            {
                                UserId = staffUser.Id,
                                EmployeeCode = s.EmpCode,
                                Department = s.Dept,
                                Designation = s.Designation,
                                StationOrZone = s.Zone,
                                IsAvailable = true,
                                JoinedAt = DateTime.UtcNow.AddMonths(-4)
                            };
                            await context.RailwayStaff.AddAsync(staffProfile);
                            await context.SaveChangesAsync();
                            createdStaffList.Add(staffProfile);
                        }
                    }
                    else
                    {
                        var existingProfile = await context.RailwayStaff.FirstOrDefaultAsync(rs => rs.UserId == staffUser.Id);
                        if (existingProfile != null)
                        {
                            createdStaffList.Add(existingProfile);
                        }
                    }
                }

                // 5. Seed Sample Passengers
                var passengerData = new[]
                {
                    new
                    {
                        Email = "passenger.rohit@gmail.com",
                        Name = "Rohit Kumar",
                        Phone = "9876543210",
                        Gender = Gender.Male
                    },
                    new
                    {
                        Email = "passenger.ananya@gmail.com",
                        Name = "Ananya Iyer",
                        Phone = "9876501234",
                        Gender = Gender.Female
                    }
                };

                var createdPassengers = new List<ApplicationUser>();

                foreach (var p in passengerData)
                {
                    var passengerUser = await userManager.FindByEmailAsync(p.Email);
                    if (passengerUser == null)
                    {
                        passengerUser = new ApplicationUser
                        {
                            UserName = p.Email,
                            Email = p.Email,
                            FullName = p.Name,
                            PhoneNumber = p.Phone,
                            EmailConfirmed = true,
                            Gender = p.Gender,
                            CreatedAt = DateTime.UtcNow.AddMonths(-2)
                        };
                        var res = await userManager.CreateAsync(passengerUser, "Passenger@RailCare2026!");
                        if (res.Succeeded)
                        {
                            await userManager.AddToRoleAsync(passengerUser, "Passenger");
                            createdPassengers.Add(passengerUser);
                        }
                    }
                    else
                    {
                        createdPassengers.Add(passengerUser);
                    }
                }

                // 6. Seed Sample Realistic Complaints
                if (!await context.Complaints.AnyAsync() && createdPassengers.Any())
                {
                    var categories = await context.ComplaintCategories.ToListAsync();
                    var p1 = createdPassengers[0];
                    var p2 = createdPassengers.Count > 1 ? createdPassengers[1] : createdPassengers[0];
                    var sHousekeeping = createdStaffList.FirstOrDefault(s => s.Department.Contains("Housekeeping")) ?? createdStaffList.FirstOrDefault();
                    var sElectrical = createdStaffList.FirstOrDefault(s => s.Department.Contains("Electrical")) ?? createdStaffList.FirstOrDefault();

                    var catToilet = categories.FirstOrDefault(c => c.Name.Contains("Toilet")) ?? categories[0];
                    var catAC = categories.FirstOrDefault(c => c.Name.Contains("AC")) ?? categories[0];
                    var catSeats = categories.FirstOrDefault(c => c.Name.Contains("Seats")) ?? categories[0];
                    var catWater = categories.FirstOrDefault(c => c.Name.Contains("Water")) ?? categories[0];
                    var catDustbin = categories.FirstOrDefault(c => c.Name.Contains("Dustbin")) ?? categories[0];

                    // Complaint 1: In Progress (AC Not Working - High Priority)
                    var c1 = new Complaint
                    {
                        ComplaintNumber = "RC-202611-00101",
                        PassengerId = p1.Id,
                        TrainNumber = "12951",
                        TrainName = "Mumbai Tejas Rajdhani Express",
                        JourneyDate = DateTime.Today.AddDays(-1),
                        BoardingStation = "Mumbai Central (MMCT)",
                        DestinationStation = "New Delhi (NDLS)",
                        CoachNumber = "B4",
                        SeatBerthNumber = "28",
                        PnrNumber = "2451098432",
                        CategoryId = catAC.Id,
                        Description = "AC cooling vent has ceased blowing cold air since Vadodara junction. Coach temperature is uncomfortably high and elderly passengers are facing distress.",
                        Priority = ComplaintPriority.High,
                        Status = ComplaintStatus.InProgress,
                        CreatedAt = DateTime.UtcNow.AddHours(-6),
                        UpdatedAt = DateTime.UtcNow.AddHours(-2),
                        CurrentAssignedStaffId = sElectrical?.Id
                    };
                    context.Complaints.Add(c1);
                    await context.SaveChangesAsync();

                    // Status Histories for C1
                    context.ComplaintStatusHistories.AddRange(
                        new ComplaintStatusHistory
                        {
                            ComplaintId = c1.Id,
                            OldStatus = null,
                            NewStatus = ComplaintStatus.Submitted,
                            ChangedByName = p1.FullName,
                            ChangedByRole = "Passenger",
                            Remarks = "Complaint lodged through RailCare portal.",
                            ChangedAt = c1.CreatedAt
                        },
                        new ComplaintStatusHistory
                        {
                            ComplaintId = c1.Id,
                            OldStatus = ComplaintStatus.Submitted,
                            NewStatus = ComplaintStatus.UnderReview,
                            ChangedByName = "System Controller",
                            ChangedByRole = "Administrator",
                            Remarks = "Verified train schedule and coach location. Dispatched to train electrical escort team.",
                            ChangedAt = c1.CreatedAt.AddMinutes(15)
                        },
                        new ComplaintStatusHistory
                        {
                            ComplaintId = c1.Id,
                            OldStatus = ComplaintStatus.UnderReview,
                            NewStatus = ComplaintStatus.AssignedToStaff,
                            ChangedByName = "System Controller",
                            ChangedByRole = "Administrator",
                            Remarks = $"Assigned to Senior Technician {sElectrical?.User?.FullName ?? "Priya Verma"}.",
                            ChangedAt = c1.CreatedAt.AddMinutes(30)
                        },
                        new ComplaintStatusHistory
                        {
                            ComplaintId = c1.Id,
                            OldStatus = ComplaintStatus.AssignedToStaff,
                            NewStatus = ComplaintStatus.InProgress,
                            ChangedByName = sElectrical?.User?.FullName ?? "Priya Verma",
                            ChangedByRole = "RailwayStaff",
                            Remarks = "Inspection started at Kota Jn. Checking thermostat and blower circuit breaker in electrical panel.",
                            ChangedAt = c1.CreatedAt.AddHours(3)
                        }
                    );

                    // Assignment for C1
                    if (sElectrical != null)
                    {
                        context.ComplaintAssignments.Add(new ComplaintAssignment
                        {
                            ComplaintId = c1.Id,
                            StaffId = sElectrical.Id,
                            AssignedAt = c1.CreatedAt.AddMinutes(30),
                            AssignedByName = "Chief Operations Admin",
                            Instructions = "Please inspect coach B4 inverter unit immediately upon arrival at Kota station.",
                            IsActive = true
                        });
                    }

                    // Complaint 2: Resolved (Toilet Cleaning - Emergency)
                    var c2 = new Complaint
                    {
                        ComplaintNumber = "RC-202611-00102",
                        PassengerId = p1.Id,
                        TrainNumber = "22436",
                        TrainName = "Vande Bharat Express",
                        JourneyDate = DateTime.Today.AddDays(-3),
                        BoardingStation = "New Delhi (NDLS)",
                        DestinationStation = "Varanasi Jn (BSB)",
                        CoachNumber = "C3",
                        SeatBerthNumber = "45",
                        PnrNumber = "4820194821",
                        CategoryId = catToilet.Id,
                        Description = "Lavatory near vestibule door 2 is clogged with standing water on the floor. Urgent deep sanitation required.",
                        Priority = ComplaintPriority.Emergency,
                        Status = ComplaintStatus.Resolved,
                        CreatedAt = DateTime.UtcNow.AddDays(-3).AddHours(2),
                        UpdatedAt = DateTime.UtcNow.AddDays(-3).AddHours(4),
                        ResolvedAt = DateTime.UtcNow.AddDays(-3).AddHours(4),
                        CurrentAssignedStaffId = sHousekeeping?.Id
                    };
                    context.Complaints.Add(c2);
                    await context.SaveChangesAsync();

                    context.ComplaintStatusHistories.AddRange(
                        new ComplaintStatusHistory
                        {
                            ComplaintId = c2.Id,
                            OldStatus = null,
                            NewStatus = ComplaintStatus.Submitted,
                            ChangedByName = p1.FullName,
                            ChangedByRole = "Passenger",
                            Remarks = "Urgent complaint submitted.",
                            ChangedAt = c2.CreatedAt
                        },
                        new ComplaintStatusHistory
                        {
                            ComplaintId = c2.Id,
                            OldStatus = ComplaintStatus.Submitted,
                            NewStatus = ComplaintStatus.AssignedToStaff,
                            ChangedByName = "System Controller",
                            ChangedByRole = "Administrator",
                            Remarks = "High priority dispatch to OBHS cleaning staff.",
                            ChangedAt = c2.CreatedAt.AddMinutes(10)
                        },
                        new ComplaintStatusHistory
                        {
                            ComplaintId = c2.Id,
                            OldStatus = ComplaintStatus.AssignedToStaff,
                            NewStatus = ComplaintStatus.InProgress,
                            ChangedByName = sHousekeeping?.User?.FullName ?? "Rajesh Sharma",
                            ChangedByRole = "RailwayStaff",
                            Remarks = "Sanitation crew deployed with bio-chemical cleaning kit.",
                            ChangedAt = c2.CreatedAt.AddMinutes(25)
                        },
                        new ComplaintStatusHistory
                        {
                            ComplaintId = c2.Id,
                            OldStatus = ComplaintStatus.InProgress,
                            NewStatus = ComplaintStatus.Resolved,
                            ChangedByName = sHousekeeping?.User?.FullName ?? "Rajesh Sharma",
                            ChangedByRole = "RailwayStaff",
                            Remarks = "Clog removed, lavatory jet cleaned, bio-floor sanitized, and room freshener sprayed. Cleanliness verified.",
                            ChangedAt = c2.ResolvedAt!.Value
                        }
                    );

                    // Add Feedback for Resolved Complaint
                    context.Feedbacks.Add(new Feedback
                    {
                        ComplaintId = c2.Id,
                        PassengerId = p1.Id,
                        Rating = 5,
                        Comments = "Remarkable speed! The on-board housekeeping supervisor arrived within 25 minutes and thoroughly cleaned the washroom. Very impressed by the prompt response.",
                        SubmittedAt = c2.ResolvedAt.Value.AddMinutes(30)
                    });

                    // Complaint 3: Submitted / Pending (Dirty Seats - Medium Priority)
                    var c3 = new Complaint
                    {
                        ComplaintNumber = "RC-202611-00103",
                        PassengerId = p2.Id,
                        TrainNumber = "12002",
                        TrainName = "Bhopal Shatabdi Express",
                        JourneyDate = DateTime.Today,
                        BoardingStation = "New Delhi (NDLS)",
                        DestinationStation = "Agra Cantt (AGC)",
                        CoachNumber = "C2",
                        SeatBerthNumber = "14",
                        PnrNumber = "6519284710",
                        CategoryId = catSeats.Id,
                        Description = "Food sauce stains and grease on seat backrest from previous passenger. Requesting seat dry cleaning or fresh headrest cover.",
                        Priority = ComplaintPriority.Medium,
                        Status = ComplaintStatus.Submitted,
                        CreatedAt = DateTime.UtcNow.AddMinutes(-45),
                        UpdatedAt = null
                    };
                    context.Complaints.Add(c3);
                    await context.SaveChangesAsync();

                    context.ComplaintStatusHistories.Add(new ComplaintStatusHistory
                    {
                        ComplaintId = c3.Id,
                        OldStatus = null,
                        NewStatus = ComplaintStatus.Submitted,
                        ChangedByName = p2.FullName,
                        ChangedByRole = "Passenger",
                        Remarks = "Complaint registered via online passenger portal.",
                        ChangedAt = c3.CreatedAt
                    });

                    // Complaint 4: Assigned To Staff (Water Not Available - High)
                    var c4 = new Complaint
                    {
                        ComplaintNumber = "RC-202611-00104",
                        PassengerId = p2.Id,
                        TrainNumber = "12301",
                        TrainName = "Howrah Rajdhani Express",
                        JourneyDate = DateTime.Today,
                        BoardingStation = "Howrah Jn (HWH)",
                        DestinationStation = "New Delhi (NDLS)",
                        CoachNumber = "A1",
                        SeatBerthNumber = "19",
                        PnrNumber = "8192047120",
                        CategoryId = catWater.Id,
                        Description = "Water taps in both washrooms of Coach A1 are completely dry since Asansol. Passengers need water for handwashing and sanitation.",
                        Priority = ComplaintPriority.High,
                        Status = ComplaintStatus.AssignedToStaff,
                        CreatedAt = DateTime.UtcNow.AddHours(-2),
                        UpdatedAt = DateTime.UtcNow.AddMinutes(-30),
                        CurrentAssignedStaffId = sHousekeeping?.Id
                    };
                    context.Complaints.Add(c4);
                    await context.SaveChangesAsync();

                    context.ComplaintStatusHistories.AddRange(
                        new ComplaintStatusHistory
                        {
                            ComplaintId = c4.Id,
                            OldStatus = null,
                            NewStatus = ComplaintStatus.Submitted,
                            ChangedByName = p2.FullName,
                            ChangedByRole = "Passenger",
                            Remarks = "Complaint submitted.",
                            ChangedAt = c4.CreatedAt
                        },
                        new ComplaintStatusHistory
                        {
                            ComplaintId = c4.Id,
                            OldStatus = ComplaintStatus.Submitted,
                            NewStatus = ComplaintStatus.AssignedToStaff,
                            ChangedByName = "Chief Operations Admin",
                            ChangedByRole = "Administrator",
                            Remarks = "Assigned to Dhanbad station water refilling supervisor and on-board lead.",
                            ChangedAt = c4.CreatedAt.AddMinutes(40)
                        }
                    );

                    if (sHousekeeping != null)
                    {
                        context.ComplaintAssignments.Add(new ComplaintAssignment
                        {
                            ComplaintId = c4.Id,
                            StaffId = sHousekeeping.Id,
                            AssignedAt = c4.CreatedAt.AddMinutes(40),
                            AssignedByName = "Chief Operations Admin",
                            Instructions = "Coordinate with Dhanbad watering team for rapid overhead tank replenishment.",
                            IsActive = true
                        });
                    }

                    // Seed Notifications
                    context.Notifications.AddRange(
                        new Notification
                        {
                            UserId = p1.Id,
                            Title = "Complaint In Progress",
                            Message = "Your complaint #RC-202611-00101 (AC Not Working) is currently being inspected by Railway Staff.",
                            ComplaintId = c1.Id,
                            IsRead = false,
                            NotificationType = "StatusUpdate",
                            CreatedAt = DateTime.UtcNow.AddHours(-2)
                        },
                        new Notification
                        {
                            UserId = p1.Id,
                            Title = "Complaint Resolved",
                            Message = "Your complaint #RC-202611-00102 (Toilet Cleaning) has been marked as Resolved. Please submit your feedback.",
                            ComplaintId = c2.Id,
                            IsRead = true,
                            NotificationType = "Resolution",
                            CreatedAt = DateTime.UtcNow.AddDays(-3).AddHours(4)
                        },
                        new Notification
                        {
                            UserId = p2.Id,
                            Title = "Complaint Registered",
                            Message = "Your complaint #RC-202611-00103 has been successfully recorded with ID RC-202611-00103.",
                            ComplaintId = c3.Id,
                            IsRead = false,
                            NotificationType = "Registration",
                            CreatedAt = DateTime.UtcNow.AddMinutes(-45)
                        }
                    );

                    await context.SaveChangesAsync();
                }

                logger.LogInformation("Database seeded successfully with initial users, roles, categories, and sample complaints.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred during database initialization.");
                throw;
            }
        }
    }
}
