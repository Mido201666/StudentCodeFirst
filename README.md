# Student Code-First – Entity Framework 6

A basic **Entity Framework Code-First** console application that:
- Creates a `SchoolDB` database automatically on first run
- Adds one `Student` record to the database

## 📁 Project Structure

```
StudentCodeFirst/
├── Program.cs          ← Entry point – adds a student & prints result
├── Student.cs          ← Student entity/model
├── SchoolContext.cs    ← DbContext connecting to SchoolDB
├── App.config          ← Connection string (LocalDB)
└── StudentCodeFirst.csproj
```

## 🚀 How to Run

1. Open the solution in **Visual Studio**
2. Make sure **NuGet** restores the `EntityFramework 6.4.4` package
3. Press **F5** to run
4. On first run, EF will automatically create the `SchoolDB` database and the `Students` table

## 📦 Requirements

- Visual Studio 2019 / 2022
- .NET Framework 4.7.2
- Entity Framework 6 (installed via NuGet)

## 🧠 Code-First Concept

Code-First means you write your **C# classes first** (like `Student`), and Entity Framework automatically generates the database schema from them — no need to design the DB manually.

| Class         | Maps to DB table |
|--------------|-----------------|
| `Student`    | `Students`      |
| `SchoolContext` | `SchoolDB` database |
