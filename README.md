# SCAIS — Smart Course Advising Information System

A Windows desktop application for Bahrain Institute of Technology that helps advisers guide their advisees. Students plan their courses, the system checks prerequisites and corequisites automatically, and advisers approve, change or decline the plans.

**Stack:** C# Windows Forms · .NET Framework 4.8 · SQL Server LocalDB · ADO.NET · MSTest

## Requirements

- Visual Studio 2022 with the **.NET desktop development** workload
- **.NET Framework 4.8** development tools and project templates
- **SQL Server Express LocalDB** (Visual Studio Installer → Individual components)

## Getting started

1. Clone the repository and open `App/App.sln` in Visual Studio.
2. Build the solution (`Ctrl+Shift+B`). NuGet restores the test packages on the first build.
3. Run the app (`F5`). The login screen opens.

The database file is `App/App/Database/SCAIS.mdf`. The build copies it next to the executable (`bin/Debug/Database/`) only when the project copy is newer, so the data you change while testing is kept between builds.

### Resetting the database

Close the app, delete `bin/Debug/Database/SCAIS.mdf` and `SCAIS_log.ldf`, then run the app again. When the database file is missing or empty, `DatabaseInitializer` creates a fresh one from the two scripts in `App/App/Database`:

1. `SCAIS_Schema.sql` — drops and recreates every table
2. `SCAIS_Seed.sql` — adds the test data

You can also run the two scripts yourself from Server Explorer (**New Query** on `SCAIS.mdf`).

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

The seed data has six semesters, from Fall 2024 to Spring 2027. Fall 2026 is the current semester and Spring 2027 is the one students plan for.

## What each role can do

### Student

| Page | What it does |
| --- | --- |
| Dashboard | Course counts, track progress, the next semester's plan and recent results |
| Academic Record | Every course taken, with grade, semester and status; search and filter by semester |
| Course Status | Curriculum progress bar and Completed, In progress and Pending columns |
| Eligible Courses | Offered courses in the student's track, marked Eligible or Blocked, with the reason |
| Course Plan | Tick courses and submit them; blocked courses and missing corequisites are caught before submitting |
| My Plans | Every submitted plan with the adviser's decision and remarks; a declined plan can be revised |

### Adviser

| Page | What it does |
| --- | --- |
| Dashboard | Advisees, plans waiting for review, approved and missing plans |
| My Advisees | Progress and plan status of each advisee; **Open** shows their stats and academic history |
| Recommend Courses | Eligible courses for an advisee with a reason for each, and what blocks the others |
| Review Plans | Pending, approved and declined plans; approve, modify or decline with remarks |
| Reports | Progression report for one advisee and plan status report for a semester, with **Print** and **Export PDF** |

### Administrator

| Page | What it does |
| --- | --- |
| Dashboard | Students, advisers, courses and students without an adviser |
| User Accounts | Add, edit and delete students, advisers and administrators |
| Course Catalog | Add and edit courses, and set their prerequisites and corequisites |
| Assign Advisees | Assign students without an adviser to an adviser |
| Course Offerings | Choose which courses each semester offers, and create new semesters |
| Specializations | Add tracks, assign courses to them and see each curriculum as a flowchart |

## Course rules

- A **prerequisite** must be completed (passed) before the course can be taken. A course still in progress does not count yet.
- A **corequisite** must be taken in the same plan, be in progress now, or be completed already.
- A failed course can be taken again.
- A student has one plan per semester. Submitting again replaces a pending or declined plan. An approved plan is locked.
- When an adviser modifies a plan, the new courses are saved and the plan is approved with the adviser's reason as the remarks.

## Running the tests

Open **Test → Test Explorer** and choose **Run All Tests**. The `App.Tests` project has 134 tests covering:

- the user models and session expiry
- password hashing (matches the hashes in the seed script)
- every input validator (email, Bahrain phone, student and adviser IDs, course codes, names, passwords, date of birth)
- translation of SQL Server error numbers into friendly messages
- the full login flow with fake repositories: login for every role, wrong passwords, 24-hour sessions, restoring and expiring sessions, logout
- prerequisite and corequisite eligibility, including plans that contain both a course and its corequisite
- requisite rules that the catalog refuses (a course requiring itself, duplicates, circular rules)
- curriculum progress, flowchart years, GPA, remaining courses and expected graduation
- the plan status report counts

The tests do not touch the real database.

## Project structure

```
App/
├── App/                     the Windows Forms application
│   ├── Data/                DatabaseConnection, DatabaseInitializer, RepositoryBase, interfaces, error translation
│   │   └── Repositories/    one repository per table group (users, courses, plans, semesters, …)
│   ├── Database/            SCAIS.mdf and the SQL scripts
│   ├── Forms/
│   │   ├── Common/          LoginForm, DashboardShell, DashboardPage, dialogs and shared pieces
│   │   ├── Student/         student pages
│   │   ├── Adviser/         adviser pages and plan review dialogs
│   │   └── Admin/           administrator pages and dialogs
│   ├── Helpers/             theme and styled controls, validation, hashing, logging, session storage
│   ├── Models/              User, Student, Adviser, Admin, Course, CoursePlan, enums, …
│   ├── Reports/             report document and printing / PDF export
│   ├── Rules/               eligibility rules (Strategy pattern)
│   ├── Services/            login, progress, planning data and report calculations
│   ├── Program.cs           entry point and global error handling
│   └── ScaisContext.cs      decides between login and dashboard at startup
└── App.Tests/               MSTest unit tests
docs/                        Enterprise Architect diagrams (.eap) and up-to-date XMI exports and pictures
UI/                          interface designs for every screen
```

## Login and sessions

- One login screen serves students, advisers and administrators. `UserFactory` creates the right user type and `OpenDashboard()` opens that role's screen.
- A successful login starts a **24-hour session**. The database stores only a hash of the session token; the token itself is saved, encrypted with Windows DPAPI, in `%LocalAppData%\SCAIS\session.dat`.
- Reopening the app within 24 hours skips the login screen. After 24 hours the user sees "Session expired" and logs in again.
- **Log out** ends the session in the database and deletes the saved token.

## Reports

- Reports are built as a `ReportDocument` (title, key figures and tables) and drawn by `ReportPrinter`.
- **Print** opens the Windows print dialog.
- **Export PDF** saves the report through Windows' built-in **Microsoft Print to PDF** printer, so no extra library is needed. If that printer is not installed, use Print and choose another PDF printer.
- Expected graduation is an estimate: it assumes 5 courses a semester and follows the prerequisite chain of the remaining courses.

## Errors and logs

- Repositories inherit `RepositoryBase`, which turns SQL Server errors into a `DataAccessException` with a plain-language message, such as a duplicate record or a lost connection.
- Pages show these messages in the app instead of crashing, and any error that is not handled shows a friendly dialog.
- Every error is written to `%LocalAppData%\SCAIS\logs\errors-<date>.log`.

## Design patterns

| Pattern | Where |
| --- | --- |
| Singleton | `DatabaseConnection` |
| Factory | `UserFactory` |
| Repository | `IRepository<T>`, `RepositoryBase` and the classes in `Data/Repositories` |
| Strategy | `IRequisiteRule`, `PrerequisiteRule`, `CorequisiteRule`, `EligibilityValidator` |

## Diagrams

`docs/` keeps the Enterprise Architect projects. The `docs/diagrams` folder has exports that match the current code:

| File | What it shows |
| --- | --- |
| `SCAIS Class Diagram.xml` | every class, for importing into Enterprise Architect (**Import Model from XMI**) |
| `SCAIS Class Diagram - Domain.png` | models, enums and their relationships |
| `SCAIS Class Diagram - Architecture.png` | repositories, services and the design patterns |
| `SCAIS ERD.xml` / `.png` | the database tables and keys |
| `SCAIS Use Case Diagram.xml` / `.png` | the use cases of each role |
| `SCAIS Sequence Diagrams.xml` / `.pdf` | one sequence diagram per use case |

## Team workflow

- Each person works in their own folders and branch, and merges into `main` often.
- `App.csproj` lists every file, so pull before adding files and push straight after.
- The class diagram in `docs/diagrams` is the reference for class and method names.
