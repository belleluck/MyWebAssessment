# README: MyWebAssessment ASP.NET MVC Application

This web application allows users to manage Projects and Tasks (Setup Page) and track working hours via a Work Sheet page.

## 📄 Assessment Instruction

- Requirement: Developed in MVC structure by ASP .NET
- Objective: Create the web application which contains the 2 pages as follow

1. Setup Page for Project and Task

- Project is main code
- Task is sub code of project
- Each project has many task
- Example,
  - Project A – task1
  - Project A – task2
  - Project B – task3
  - Project B – task4

2. Work Sheet page

- Provide input form which contains columns: Date, Time In, Timeout, Work Hours, Project and Task
- The form is inline edit, which allow to add row and delete row for work sheet
- Select date by date picker
- Input Time in and Timeout by masking HH:mm
- Work Hours is calculated automatically with formula Time Out minus Time In, 9am to 1pm is 4 working hours
- For Project and Task, they are selected from dropdown list which retrieved from setup page
- When choose project from dropdown, sub code dropdown need to be refresh and only show those sub code belong to selected project
- Must prevent duplicate project and task at the same day

---

## 🔧 Requirements

- .NET SDK 6.0+ (or latest LTS)
- Visual Studio 2022+ or VS Code with C# extensions
- SQLite (optional viewer: DB Browser for SQLite)

---

## 🚀 Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/belleluck/MyWebAssessment.git
cd MyWebAssessment
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Apply migrations (generate database)

```bash
dotnet ef database update
```

If you haven’t created any migration yet:

```bash
dotnet ef migrations add InitialCreate
```

### 4. Run the application

```bash
dotnet run
```

Then open your browser at: `https://localhost:5001` or `http://localhost:5000` or any port that your device use for running this project

---

## 📄 Project Structure

- `Models/` — Entity classes (`ProjectModel`, `TaskItemModel`, `WorkSheetEntryModel`)
- `Controllers/` — MVC logic (`SetupController`, `WorkSheetController`)
- `Views/Setup/Index.cshtml` — Project/Task setup page
- `Views/WorkSheet/Index.cshtml` — Work Sheet entry page
- `AppDbContext.cs` — EF Core database context

---

## ✅ Usage

1. **Setup Page:** Add projects and tasks.
2. **Work Sheet Page:** Log date, time in/out, calculate hours, and select project/task.

---

## 💡 Notes

- SQLite database is used by default (see `appsettings.json`)
- All data is stored locally
- Prevents duplicate project + task entries on the same date

---

## 🛠 Useful Commands

### Update DB Schema

```bash
dotnet ef migrations add SomeMigrationName
```

### Revert Last Migration

```bash
dotnet ef migrations remove
```

### Delete & Recreate DB (for clean testing)

```bash
dotnet ef database drop
```

---

## 🔗 Dependencies

- Microsoft.EntityFrameworkCore
- Microsoft.EntityFrameworkCore.Sqlite
- Microsoft.EntityFrameworkCore.Tools
- ASP.NET Core MVC
