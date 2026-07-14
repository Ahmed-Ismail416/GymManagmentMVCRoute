# Gym Management System 🏋️‍♂️

A modern Gym Management web application built with **ASP.NET Core 9.0 MVC**, using **Entity Framework Core (EF Core)** and **SQL Server** for backend operations. The project is designed with a clean separation of concerns:
- **Presentation/Web Layer (`studymvc`)**: Controls views, layouts, and routing.
- **Service/Logic Layer (`GymManagement.PL`)**: Manages business logic, file uploading, and validation.
- **Data Access Layer (`GymManagment.DAL`)**: Handles data storage, migrations, database configurations, repositories, and the Unit of Work pattern.

---

## 🌟 Key Features

- **Member Management**: Create, view, update, and delete gym members, complete with health record tracking and photo attachments.
- **Membership Plans**: Define and assign subscriptions/membership plans to members.
- **Trainer Management**: Manage trainers, their specialties (General Fitness, Yoga, Boxing, CrossFit), and contact details.
- **Session Scheduling**: Schedule, edit, and categorize workouts/sessions with Trainer allocation and double-booking checks.
- **Live Dashboard Statistics**: Displays real-time calculations directly from the database on the home page:
  - **Total Members**: Overall registered members.
  - **Active Members**: Count of unique members with active/non-expired memberships.
  - **Trainers**: Number of registered gym trainers.
  - **Upcoming Sessions**: Count of training sessions scheduled in the future.
  - **Ongoing Sessions**: Count of sessions currently in progress.
  - **Completed Sessions**: Count of training sessions that have finished.

---

## 🏗️ Architecture & Core Components

```mermaid
graph TD
    studymvc[studymvc - Web/MVC Layer] --> GymManagement.PL[GymManagement.PL - Services/ViewModels]
    GymManagement.PL --> GymManagment.DAL[GymManagment.DAL - EF Core & Repositories]
```

### 1. Presentation/Web (`studymvc`)
Contains Razor views (`cshtml`), controllers (`HomeController`, `MemberController`, etc.), authentication/authorization, and middleware configurations.

### 2. Services (`GymManagement.PL`)
Contains core business services registered via dependency injection:
- `IMemberService` & `MemberService`
- `ITrainerService` & `TrainerService`
- `ISessionService` & `SessionService`
- `IHomeStatsService` & `HomeStatsService` (Fetches dynamic database counts for the home page)
- `IAttachmentService` & `AttachmentService` (Handles media uploads)

### 3. Data Access (`GymManagment.DAL`)
Provides connection details, migrations, and database entities:
- **`GymDbContext`**: Primary Database Context.
- **Unit of Work & Generic Repository**: Decouples services from DB access logic.
- **Entities**: `Member`, `Trainer`, `Session`, `Plan`, `MemberShip`, `Booking`, `Category`, `HealthRecord`.

---

## 🚀 Getting Started

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server (LocalDB or Express)

### Database Configuration
Ensure the connection string is correctly configured in `studymvc/appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=GymDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

### Installation & Run
1. Clone the repository and navigate to the project directory:
   ```bash
   cd studymvc
   ```
2. Restore NuGet dependencies:
   ```bash
   dotnet restore
   ```
3. Update database and run the app:
   ```bash
   dotnet run --project studymvc
   ```
   *(The database will migrate and seed automatically on startup via `app.MigrateAndSeedDataBaseAsync()`)*
