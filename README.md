# Ef-core-1

An Entity Framework Core code-first exercise (C#). It models a training center and creates the schema in SQL Server through a migration.

## Model

Entities in `Assignment1/Models`: `Student`, `Instructor`, `Department`, `Course`, `Topic`, plus the join entities `StudentCourse` and `CourseInstructor`.

Relationships are set in `DbContexts/Iti.cs` with the Fluent API:

- Student and Course: many-to-many through `StudentCourse` (composite key).
- Instructor and Course: many-to-many through `CourseInstructor` (composite key).
- Student belongs to a Department; Instructor belongs to a Department.
- Course belongs to a Topic.
- Department has a head instructor.

## Run it

Needs the .NET SDK and a local SQL Server. The connection string is set in `Iti.cs` (`Server=.;Database=ITI;Trusted_Connection=True`).

```bash
cd Assignment1
dotnet ef database update
```

`Program.cs` is empty, so the app does not do anything beyond creating the database.
