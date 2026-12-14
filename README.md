# SCAIS — Smart Course Advising Information System

A Windows desktop application for Bahrain Institute of Technology that helps advisers guide their advisees. Students plan their courses, the system checks prerequisites and corequisites automatically, and advisers approve or change the plans.

**Stack:** C# Windows Forms · .NET Framework 4.8 · SQL Server LocalDB · ADO.NET · MSTest

## Requirements

- Visual Studio 2022 with the **.NET desktop development** workload
- **.NET Framework 4.8** development tools and project templates
- **SQL Server Express LocalDB** (Visual Studio Installer → Individual components)

## Getting started

1. Clone the repository and open `App/App.sln` in Visual Studio.
2. Build the solution (`Ctrl+Shift+B`). NuGet restores the test packages on the first build.
3. Run the app (`F5`). The login screen opens.

The database file is `App/App/Database/SCAIS.mdf`. Each build copies it next to the executable (`bin/Debug/Database/`), and the app works on that copy.

### Resetting the database

In Server Explorer, open `SCAIS.mdf`, choose **New Query**, then run:

1. `App/App/Database/SCAIS_Schema.sql` — drops and recreates every table
2. `App/App/Database/SCAIS_Seed.sql` — adds the test data

## Test accounts

Every account uses the password **`Password123`**.

| Role | Email | Notes |
| --- | --- | --- |
| Administrator | `sara.jaffar@bit.edu.bh` | |
| Adviser | `hassan.ali@bit.edu.bh` | has 3 advisees |
| Adviser | `noor.saleh@bit.edu.bh` | no advisees |
| Student | `fatima.ahmed@bit.edu.bh` | Database track, full history, one plan waiting for review |
| Student | `ali.hasan@bit.edu.bh` | Programming track |
| Student | `zainab.mahdi@bit.edu.bh` | Cybersecurity track |
| Student | `maryam.isa@bit.edu.bh` | no adviser assigned yet |

## Running the tests

Open **Test → Test Explorer** and choose **Run All Tests**. The `App.Tests` project covers:

- the user models and session expiry
- password hashing (matches the hashes in the seed script)
- every input validator (email, Bahrain phone, student and adviser IDs, course codes, names, passwords, date of birth)
- translation of SQL Server error numbers into friendly messages
- the full login flow with fake repositories: login for every role, wrong passwords, 24-hour sessions, restoring and expiring sessions, logout

The tests do not touch the real database.

## Project structure

```
App/
├── App/                     the Windows Forms application
│   ├── Data/                DatabaseConnection, RepositoryBase, interfaces, error translation
│   │   └── Repositories/    UserRepository, SessionRepository, …
│   ├── Database/            SCAIS.mdf and the SQL scripts
│   ├── Forms/
│   │   ├── Common/          LoginForm, DashboardShell, DashboardPage, NoticePage
│   │   ├── Student/
│   │   ├── Adviser/
│   │   └── Admin/
│   ├── Helpers/             theme and styled controls, validation, hashing, logging, session storage
│   ├── Models/              User, Student, Adviser, Admin, enums, …
│   ├── Reports/
│   ├── Rules/               prerequisite and corequisite rules
│   ├── Services/            LoginService, UserFactory, CurrentSession
│   ├── Program.cs           entry point and global error handling
│   └── ScaisContext.cs      decides between login and dashboard at startup
└── App.Tests/               MSTest unit tests
docs/                        Enterprise Architect diagrams
UI/                          interface designs for every screen
```

## Login and sessions

- One login screen serves students, advisers and administrators. `UserFactory` creates the right user type and `OpenDashboard()` opens that role's screen.
- A successful login starts a **24-hour session**. The database stores only a hash of the session token; the token itself is saved, encrypted with Windows DPAPI, in `%LocalAppData%\SCAIS\session.dat`.
- Reopening the app within 24 hours skips the login screen. After 24 hours the user sees "Session expired" and logs in again.
- **Log out** ends the session in the database and deletes the saved token.

## Adding your pages

Each role already has a dashboard with a sidebar menu: `Forms/Student/StudentDashboard.cs`, `Forms/Adviser/AdviserDashboard.cs` and `Forms/Admin/AdminDashboard.cs`. Menu items that are not built yet show a "coming soon" notice.

1. Build your page as a `UserControl` in your folder. Inherit `DashboardPage` to get `AddStats`, `AddColumns`, `Card`, `Stat` and `Alert`, and use `GridStyle.Create(...)` for tables.
2. In your role's dashboard, replace that menu item's `NoticePage.ComingSoon(...)` with `() => new YourPage(...)`.
3. Get the logged-in user from the user passed to the dashboard, or from `CurrentSession.User`.
4. Inside `Forms/Student`, `Forms/Adviser` and `Forms/Admin`, refer to the model classes as `Models.Student`, `Models.Adviser` and `Models.Admin` (or with a `using` alias). The folder namespaces have the same names, so a plain `Student` there means the namespace.

## Errors and logs

- Repositories inherit `RepositoryBase`, which turns SQL Server errors into a `DataAccessException` with a plain-language message, such as a duplicate record or a lost connection.
- Any error that is not handled shows a friendly dialog instead of crashing.
- Every error is written to `%LocalAppData%\SCAIS\logs\errors-<date>.log`.

## Design patterns

| Pattern | Where |
| --- | --- |
| Singleton | `DatabaseConnection` |
| Factory | `UserFactory` |
| Repository | `IRepository<T>` and the classes in `Data/Repositories` |
| Strategy | `IRequisiteRule`, `PrerequisiteRule`, `CorequisiteRule`, `EligibilityValidator` |

## Team workflow

- Each person works in their own folders and branch, and merges into `main` often.
- `App.csproj` lists every file, so pull before adding files and push straight after.
- The class diagram in `docs/` is the contract for class and method names.
