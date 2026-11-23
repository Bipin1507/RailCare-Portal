# 🚆 RailCare – Smart Train Coach Cleanliness & Maintenance Complaint Management System
> **"Your Comfort, Our Responsibility."**  
> An enterprise-grade, responsive railway passenger assistance and complaint management web application built with **C#**, **ASP.NET Core MVC (.NET 11 / .NET 8+)**, **Entity Framework Core**, **Microsoft SQL Server**, **ASP.NET Core Identity**, **Bootstrap 5**, and **Chart.js**.

---

## 📋 Table of Contents
1. [Project Overview](#-project-overview)
2. [Technology Stack](#-technology-stack)
3. [Architecture & Design](#-architecture--design)
4. [Key Features & Role Portals](#-key-features--role-portals)
5. [Database Schema & Seeded Data](#-database-schema--seeded-data)
6. [Demo User Credentials](#-demo-user-credentials)
7. [Software Requirements](#-software-requirements)
8. [Setup & Running Instructions](#-setup--running-instructions)
9. [Visual Studio 2022 Integration](#-visual-studio-2022-integration)
10. [Academic Presentation Notes](#-academic-presentation-notes)

---

## 🌟 Project Overview

**RailCare** is an end-to-end web portal designed to modernize coach cleanliness and maintenance redressal across passenger train journeys. In real-world train transit, passengers frequently face unhygienic washrooms, uncleaned berths, overflowing dustbins, non-functional air conditioning, or water shortages, but lack an accountable, transparent mechanism to report issues and track remediation in real-time.

RailCare bridges this latency by connecting:
1. **Passengers** travelling on board trains who report issues with coach and seat targeting.
2. **On-Board Housekeeping Staff (OBHS) and Escort Electricians** who inspect fixtures and log resolution remarks.
3. **Divisional Railway Administrators** who monitor operational metrics, reassign tasks, and analyze failure patterns via interactive Chart.js reports.

---

## 🛠 Technology Stack

| Layer | Technologies |
| :--- | :--- |
| **Backend & Runtime** | C# 13, ASP.NET Core MVC (.NET 11 / .NET 8+), Visual Studio 2022 |
| **Architecture** | Model-View-Controller (MVC) with clean Service & Repository separation |
| **Database & ORM** | Microsoft SQL Server (LocalDB / Express) & Entity Framework Core |
| **Authentication** | ASP.NET Core Identity with PBKDF2 hashing & cookie session management |
| **Authorization** | 3-Tier Role-Based Access Control (`Administrator`, `RailwayStaff`, `Passenger`) |
| **Frontend Framework** | HTML5, CSS3, JavaScript (ES6+), Bootstrap 5.3 |
| **Icons & Typography** | Font Awesome 6.5, Bootstrap Icons, Segoe UI typography |
| **Data Visualizations** | Chart.js 4.4 (Doughnut, Bar, Line, and Polar Area charts) |
| **File Storage** | Safe multi-image upload pipeline with extension & 5MB size validation |

---

## 🏛 Architecture & Design

The solution follows a clean, modular structure:

```
c:\aiml\RailCare\
├── RailCare.sln                      # Visual Studio 2022 Classic Solution
├── RailCare.slnx                     # Modern Visual Studio Solution Format
├── Launch_RailCare_Portal.bat        # One-Click Launch Script
└── RailCare.Web\                     # Main ASP.NET Core MVC Project
    ├── Controllers\
    │   ├── AccountController.cs      # Login, Register, Profile, Role Routing
    │   ├── HomeController.cs         # Landing page, Public Tracker, FAQs, Contact
    │   ├── PassengerController.cs    # Grievance intake, My Complaints, Notifications
    │   ├── StaffController.cs        # Assigned queue, Photo inspect, Status updater
    │   └── AdminController.cs        # KPIs, Staff roster, Reports & Analytics
    ├── Models\
    │   ├── Entities\                 # EF Core Domain Entities
    │   └── Enums\                    # Priority, Status, and Gender Enums
    ├── ViewModels\                   # Strongly typed ViewModels for forms and charts
    ├── Data\
    │   ├── ApplicationDbContext.cs   # IdentityDbContext with relationships and indexes
    │   └── DbInitializer.cs          # Database seeder with realistic trains and complaints
    ├── Services\
    │   ├── ComplaintService.cs       # Complaint numbering, triage, feedback, assignments
    │   ├── NotificationService.cs    # In-app notifications & read receipts
    │   ├── AnalyticsService.cs       # KPI counters, Chart.js aggregates, staff rates
    │   └── FileStorageService.cs     # Safe image validation & storage
    ├── Views\                        # Razor views with responsive UI layouts
    └── wwwroot\                      # CSS, JavaScript, uploaded evidence photos
```

---

## 🚀 Key Features & Role Portals

### 1. 🌐 Landing Page & Public Grievance Tracking
- **Hero Section**: High-contrast railway aesthetic with *"Your Journey Deserves a Clean and Safe Coach."*
- **Quick Grievance Tracker**: Direct lookup form by Complaint ID without requiring login.
- **12 Interactive Problem Cards**: Pre-selects category for immediate complaint submission (Toilet Cleaning, Dirty Coach, Unclean Seats, Water Availability, AC Not Working, Fan Not Working, Broken Lights, Broken Windows, Dustbin Overflow, Plumbing, Electrical, Other).
- **Workflow & Stats**: 4-step infographic, live counter statistics, FAQs, and passenger advisory.

### 2. 👤 Passenger Portal
- **Dashboard**: Personalized welcome greeting, 4 KPI cards (Total, Pending, In Progress, Resolved), quick action sidebar, and recent complaints table.
- **Submit Complaint Module**:
  - Validates train number, train name, journey date, boarding/destination stations, coach number (e.g. `B4`), seat/berth number, and optional PNR.
  - Category selector, priority picker (`Low`, `Medium`, `High`, `Emergency`), and detailed problem description.
  - Image upload with live client-side preview (up to 3 photos, JPG/PNG, 5MB limit).
  - Quick demo auto-fill toolbar for rapid evaluation.
- **Submission Confirmation**: Generates a unique Complaint ID (e.g., `RC-202611-00101`) with a copy-to-clipboard button and direct tracking links.
- **My Complaints Page**: Searchable, filterable table showing submission dates, priorities, assigned staff, and resolution ratings.
- **Feedback & Rating System**: Unlocks after ticket resolution allowing 1–5 star ratings and written reviews.
- **In-App Notification Center**: Alerts on registration, staff assignment, progress notes, and resolution.

### 3. 🛡 Railway Staff Portal
- **Dashboard**: Tailored workspace for on-board housekeeping and maintenance supervisors.
- **Assigned Complaints Queue**: Filterable by status (`AssignedToStaff`, `InProgress`, `Resolved`).
- **Inspection & Status Updater**:
  - Displays passenger details, coach, seat, and uploaded photographic evidence.
  - Form to update status to *In Progress*, *Resolved*, *Closed*, or *Rejected*.
  - Logs mandatory work progress remarks (e.g., *"Lavatory jet cleaned and sanitized"*).
  - Complete timestamped audit history timeline.

### 4. ⚡ Administrator Control Center
- **Executive Dashboard**:
  - 8 KPI cards: Total Complaints, Pending Triage, In Progress, Resolved, High/Emergency count, Average Resolution Hours, Staff count, and Registered Passengers.
  - Chart.js category pie chart & status distribution bar chart.
- **Complaint Management Desk**: Master table with multi-factor filters (Status, Priority, Category, text search).
- **Staff Assignment & Triage**: Assign/reassign tickets to available staff members with special instructions.
- **Priority Escalation**: Adjust severity from Low to Emergency.
- **Staff & Passenger Management**: Register new staff with employee codes and toggle passenger account access.
- **Category Management**: Create new complaint classifications with custom Font Awesome icons.
- **Reports & Operational Analytics**:
  - Date-range filterable Chart.js analytics: Category doughnut chart, status bar chart, monthly trend line chart, and priority polar chart.
  - Staff performance ranking table with resolution rate percentage and average star rating.
- **Broadcast System**: Publish urgent announcements to all registered passengers.

---

## 🗄 Database Schema & Seeded Data

RailCare is pre-configured with Entity Framework Core migrations and an automatic database initializer (`DbInitializer.cs`).

### Core Database Entities:
1. `ApplicationUsers`: Inherits from `IdentityUser` (FullName, Gender, CreatedAt, IsActive).
2. `Complaints`: Master ticket records with unique indexed `ComplaintNumber`, train details, coach, seat, priority, status, and timestamps.
3. `ComplaintCategories`: 12 pre-seeded issue categories with descriptions and Font Awesome icons.
4. `ComplaintImages`: Attached evidence photos with size, mime-type, and relative file path.
5. `ComplaintStatusHistories`: Immutable audit trail of every status transition with actor details and remarks.
6. `RailwayStaff`: Staff profiles linked 1-to-1 with ApplicationUser (EmployeeCode, Department, Designation, Station/Zone, IsAvailable).
7. `ComplaintAssignments`: History of control room allocations to escort personnel.
8. `Notifications`: In-app alerts linked to passenger and staff user IDs.
9. `Feedback`: 1-5 star ratings and reviews submitted by passengers upon resolution.

---

## 🔑 Demo User Credentials

The database is pre-seeded with realistic test accounts across all three user roles:

| Role | Email Address | Password | Name & Department |
| :--- | :--- | :--- | :--- |
| **Administrator** | `admin@railcare.gov.in` | `Admin@RailCare2026!` | Chief Divisional Operations Admin |
| **Railway Staff** | `staff.rajesh@railcare.gov.in` | `Staff@RailCare2026!` | Rajesh Sharma (Housekeeping Supervisor) |
| **Railway Staff** | `staff.priya@railcare.gov.in` | `Staff@RailCare2026!` | Priya Verma (Electrical Technician) |
| **Railway Staff** | `staff.amit@railcare.gov.in` | `Staff@RailCare2026!` | Amit Patel (Coach Maintenance Engineer) |
| **Passenger** | `passenger.rohit@gmail.com` | `Passenger@RailCare2026!` | Rohit Kumar |
| **Passenger** | `passenger.ananya@gmail.com` | `Passenger@RailCare2026!` | Ananya Iyer |

> **Tip:** The Login page features clickable **Quick Demo Role Buttons** that auto-fill credentials with one click!

---

## ⚙️ Software Requirements

- **Operating System:** Windows 10 / Windows 11
- **.NET SDK:** .NET 8.0 or later (installed with .NET 11 / 10 runtime)
- **Database:** Microsoft SQL Server (LocalDB, SQL Express, or Standard SQL Server)
  - Default connection string targets `Server=(localdb)\mssqllocaldb;Database=RailCareDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True`
  - Features intelligent automatic fallback to local SQLite (`RailCare.db`) if SQL Server service is not active in the local testing environment.
- **IDE:** Visual Studio 2022 (version 17.0+), Visual Studio Code, or Rider.

---

## 🚀 Setup & Running Instructions

### Method 1: One-Click Batch Launcher (Recommended)
Double-click the `Launch_RailCare_Portal.bat` file in `c:\aiml\RailCare\`.  
It starts the server and opens `http://localhost:5118` in your default browser.

### Method 2: Command Line (dotnet CLI)
Open PowerShell or Command Prompt:

```powershell
# Navigate to the project directory
cd C:\aiml\RailCare\RailCare.Web

# Run the project
dotnet run --launch-profile "http"
```

Open your browser and navigate to:
```
http://localhost:5118
```

---

## 💻 Visual Studio 2022 Integration

1. Launch **Visual Studio 2022**.
2. Select **Open a project or solution**.
3. Browse to `C:\aiml\RailCare\RailCare.sln` (or `RailCare.slnx`).
4. Ensure the startup project is set to **`RailCare.Web`**.
5. Press **F5** (or **Ctrl + F5**) to launch in Debug or Release mode.
6. The application will automatically create the database schema, apply Identity tables, and seed the initial users and sample complaints on first run.

---

## 🎓 Academic Presentation Notes

When presenting this project for an engineering or degree evaluation:

1. **Architecture Walkthrough:** Highlight the MVC separation with independent Service abstractions (`IComplaintService`, `INotificationService`, `IAnalyticsService`, `IFileStorageService`).
2. **Security & Identity:** Explain ASP.NET Core Identity password hashing, cookie-based session management, and role-based authorization attributes (`[Authorize(Roles = "...")]`).
3. **Database Relational Integrity:** Point out foreign key cascading restrictions in `ApplicationDbContext.OnModelCreating`, indexed complaint numbers, and the immutable `ComplaintStatusHistories` audit table.
4. **End-to-End Workflow Demonstration:**
   - Log in as Passenger (`passenger.rohit@gmail.com`) &rarr; lodge a complaint with photo preview &rarr; note generated ID.
   - Open Public Tracker &rarr; show initial *Submitted* timeline.
   - Log in as Admin (`admin@railcare.gov.in`) &rarr; assign complaint to Staff.
   - Log in as Staff (`staff.rajesh@railcare.gov.in`) &rarr; update status to *Resolved* with work remarks.
   - Log back in as Passenger &rarr; view updated status, check notification, and submit a 5-star rating with comments.
   - View Admin Reports &rarr; show how the resolution updates the Chart.js visual charts.

---

*RailCare Portal – Engineered with pride for Indian Railways passenger excellence.*
