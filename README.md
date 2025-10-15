## EXPENSE_TRACKER

An ASP.NET Core MVC application to track personal income and expenses by categories, visualize metrics, and manage transactions.

### Project Overview
- Manage categories and transactions (CRUD)
- Track amounts, dates, and notes; optional transaction names
- View summarized metrics over time
- Seed default categories on first run

### Features Implemented
- Category management: create, edit, delete, list
- Transaction management: create, edit, delete, list
- Transaction name support (via migration `AddTransactionName`)
- Dashboard/metrics view
- Server-side validation and unobtrusive client validation
- Middleware to ensure default categories
- EF Core with code‑first migrations

### Tech Stack
- ASP.NET Core 3.1 (MVC)
- Entity Framework Core
- SQL Server / LocalDB (configurable)
- Bootstrap 4, jQuery, jQuery Validation

---

### Setup Instructions (How to Run)

1) Prerequisites
- .NET Core SDK 3.1
- SQL Server (Developer/Express) or LocalDB
- Git

2) Clone the repository
```bash
git clone <your-repo-url>
cd EXPENSE_TRACKER/EXPENSE_TRACKER
```

3) Configure connection string
- Update `appsettings.Development.json` (or `appsettings.json`) `ConnectionStrings.DefaultConnection` to your SQL Server/LocalDB instance. Example for LocalDB:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ExpenseTrackerDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

4) Restore, build, and apply migrations
```bash
dotnet restore
dotnet build

# If dotnet-ef is not installed:
dotnet tool install --global dotnet-ef

# Apply EF Core migrations
dotnet ef database update
```

5) Run the app
```bash
dotnet run
# or use Visual Studio: Open solution and press F5
```

6) Seed data
- Default categories are auto-created via middleware on first request.

---

### Repository Structure
```
EXPENSE_TRACKER/
  EXPENSE_TRACKER/
    Controllers/        # MVC controllers (Categories, Transactions, Metrics, Home)
    Data/               # DbContext and seeding
    Middleware/         # Ensure default categories
    Migrations/         # EF Core migrations
    Models/             # Domain models and view models
    Views/              # Razor views
    wwwroot/            # Static assets (css/js/libs)
    Startup.cs          # App + middleware pipeline setup
    Program.cs          # Host builder
```

---

### Team Members and Contributions

Fill in your group details below.

| Name | Role | Key Contributions |
|------|------|-------------------|
| Member 1 | Backend | EF Core models, migrations, controllers |
| Member 2 | Frontend | Razor views, UI/UX, validation |
| Member 3 | QA/DevOps | Testing, build/run scripts, README |

Add brief individual contribution notes if required by your rubric.

---

### How to Contribute (Workflow)
```bash
# Create feature branch
git checkout -b feature/<short-name>

# Stage and commit changes
git add .
git commit -m "feat: <concise summary>"

# Push and open PR
git push -u origin feature/<short-name>
```

---

### Submission Checklist
- README updated with overview, features, setup, and team contributions
- Clean commit history with meaningful messages
- App builds and runs locally (`dotnet run`)
- Database created and migrations applied (`dotnet ef database update`)
- Screenshots/GIFs added if required by your instructor (optional)

---

### License
Add your chosen license here (e.g., MIT) if required.


