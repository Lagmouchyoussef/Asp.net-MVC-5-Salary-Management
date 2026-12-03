<div align="center">

# 👥 Salary Management

### Employee and department management with ASP.NET MVC 5 and Entity Framework 6 (Code First)

<br/>

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8.1-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![ASP.NET MVC](https://img.shields.io/badge/ASP.NET%20MVC-5.2.9-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Entity Framework](https://img.shields.io/badge/Entity%20Framework-6.5.2-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.2.3-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)
![jQuery](https://img.shields.io/badge/jQuery-3.7.0-0769AD?style=for-the-badge&logo=jquery&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white)

<br/>

<img src="https://skillicons.dev/icons?i=cs,dotnet,bootstrap,html,css,js,jquery,visualstudio,git&perline=9" alt="Technologies used" />

<br/><br/>

<img src="docs/images/02-employees.png" alt="Employee list with the search form" width="85%" />

</div>

---

## 📑 Table of contents

1. [About the project](#-about-the-project)
2. [Features](#-features)
3. [Screenshots](#-screenshots)
4. [Tech stack](#-tech-stack)
5. [Data model](#-data-model)
6. [Project structure](#-project-structure)
7. [Quick start](#-quick-start)
8. [Step-by-step guide for beginners](#-step-by-step-guide-for-beginners)
9. [Known limitations](#-known-limitations)
10. [Troubleshooting](#-troubleshooting)
11. [Author](#-author)

---

## 🎯 About the project

**Salary Management** is a web application that manages **employees** and the **departments** they belong to. It is a classic **ASP.NET MVC 5** application running on the **.NET Framework**, with data stored in SQL Server through **Entity Framework 6** using the **Code First** approach.

What you will find in this project:

- the **MVC pattern** with controllers and Razor views,
- two related model classes configured with **data annotations**,
- a database **generated from the C# classes**,
- **related data** displayed with `Include()`,
- a **drop-down list** of departments loaded with `ViewBag` and `SelectList`,
- a **search form** to find employees by last name and by department.

---

## ✨ Features

| | Feature | Details |
|---|---|---|
| 👤 | **Employees** | List, create, edit, view the details and delete employees |
| 🏢 | **Departments** | List, create, edit, view the details and delete departments |
| 🔗 | **Relationship** | Each employee belongs to a department, and the list shows the department **description** instead of its id |
| 📋 | **Drop-down list** | The department is chosen from a list when creating or editing an employee, and the current one is pre-selected when editing |
| 🔎 | **Search** | Filter employees by last name and by department |
| ✅ | **Validation** | Required fields and length rules on names, job title and department description |
| 🗄️ | **Automatic database** | The database and its tables are created on first run |

---

## 📸 Screenshots

> All screenshots were taken from the running application.

<table>
  <tr>
    <td align="center" width="50%">
      <img src="docs/images/02-employees.png" alt="Employee list" /><br/>
      <sub><b>Employee list</b> with the department description and the search form</sub>
    </td>
    <td align="center" width="50%">
      <img src="docs/images/03-employee-search.png" alt="Employee search result" /><br/>
      <sub><b>Search by last name</b> (<code>?EmployeeLastName=Bouferra</code>)</sub>
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <img src="docs/images/04-departments.png" alt="Department list" /><br/>
      <sub><b>Department list</b></sub>
    </td>
    <td align="center" width="50%">
      <img src="docs/images/05-employee-details.png" alt="Employee details" /><br/>
      <sub><b>Employee details</b> with the department description</sub>
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <img src="docs/images/06-department-validation.png" alt="Department validation" /><br/>
      <sub><b>Validation</b> on the department form</sub>
    </td>
    <td align="center" width="50%">
      <img src="docs/images/01-home.png" alt="Home page" /><br/>
      <sub><b>Home page</b> and navigation bar</sub>
    </td>
  </tr>
</table>

---

## 🧰 Tech stack

| Layer | Technology | Version |
|---|---|---|
| Language | C# | |
| Framework | ASP.NET MVC (.NET Framework) | MVC 5.2.9 on .NET Framework 4.8.1 |
| Views | Razor | 3.2.9 |
| ORM | Entity Framework (Code First) | 6.5.2 |
| Database | SQL Server LocalDB | installed with Visual Studio |
| Front end | Bootstrap and jQuery | 5.2.3 and 3.7.0 |
| Client validation | jQuery Validation and Unobtrusive Validation | 1.19.5 and 3.2.11 |
| IDE | Visual Studio | 2026 |

---

## 🧬 Data model

```mermaid
erDiagram
    DEPARTMENT ||--o{ EMPLOYEE : "has"

    DEPARTMENT {
        int Id PK
        string Description
    }

    EMPLOYEE {
        int Id PK
        string LastName
        string FirstName
        string JobTitle
        double Salary
        datetime DateOfBirth
        string Email
        int Phone
        int DepartmentId FK
    }
```

One **department** has many **employees**. An employee belongs to exactly one department.

---

## 📁 Project structure

```text
SalaryManagement/
├── README.md
├── SalaryManagement.slnx
├── docs/
│   └── images/                       ← screenshots used in this README
└── SalaryManagement/
    ├── App_Start/
    │   ├── RouteConfig.cs            ← URL pattern {controller}/{action}/{id}
    │   ├── BundleConfig.cs           ← CSS and JavaScript bundles
    │   └── FilterConfig.cs
    ├── Controllers/
    │   ├── HomeController.cs
    │   ├── DepartmentController.cs
    │   └── EmployeeController.cs     ← search and drop-down list live here
    ├── Migrations/
    │   ├── …_InitialCreate.cs
    │   └── Configuration.cs          ← migration settings
    ├── Models/
    │   ├── Department.cs
    │   ├── Employee.cs
    │   └── EmployeeContext.cs        ← the database context
    ├── Views/
    │   ├── Department/   (Index, Create, Edit, Details, Delete)
    │   ├── Employee/     (Index, Create, Edit, Details, Delete)
    │   ├── Home/
    │   └── Shared/       (_Layout, Error)
    ├── Global.asax.cs                ← application start-up
    ├── Web.config                    ← connection string and settings
    └── packages.config               ← NuGet packages
```

---

## 🚀 Quick start

### Prerequisites

| Tool | Notes |
|---|---|
| **Visual Studio** | with the *ASP.NET and web development* workload |
| **.NET Framework 4.8.1** | the targeting pack is installed with that workload |
| **SQL Server LocalDB** | installed with Visual Studio. Check it with `sqllocaldb info` |

### Run the application

1. Open **`SalaryManagement.slnx`** in Visual Studio.
2. Wait for the NuGet packages to restore (Visual Studio does it automatically on build).
3. Press **F5**.
4. The browser opens on **`/Employee/Index`**.

On the first run, Entity Framework **creates the `SalaryManagementDB` database** and its tables automatically. The database starts empty, so add a few departments and employees through the interface.

### Connection string

`SalaryManagement/Web.config`:

```xml
<connectionStrings>
  <add name="DefaultConnection"
       connectionString="Data Source=(LocalDb)\MSSQLLocalDB;Initial Catalog=SalaryManagementDB;Integrated Security=True;MultipleActiveResultSets=True"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

| Part | Meaning |
|---|---|
| `(LocalDb)\MSSQLLocalDB` | the lightweight SQL Server instance bundled with Visual Studio. Use `.\SQLEXPRESS` for SQL Server Express |
| `Initial Catalog` | the database name |
| `Integrated Security=True` | Windows authentication, so no password is stored |

---

## 🎓 Step-by-step guide for beginners

This guide rebuilds the project from nothing. Run the application after each major step.

> 💡 **Vocabulary**
> **MVC**: *Model* = data, *View* = what the user sees, *Controller* = the code that connects them.
> **Code First**: you write C# classes and the database is generated from them.
> **Scaffolding**: Visual Studio generates a controller and its views from a model.
> **Data annotation**: an attribute such as `[Required]` that configures a field.

### Step 1 · Create the project

In Visual Studio: **Create a new project → ASP.NET Web Application (.NET Framework)**.

- Project name: `SalaryManagement`
- Framework: **.NET Framework 4.8.1**
- Template: **MVC**
- Authentication: **No Authentication**

> ⚠️ Do **not** choose *ASP.NET Core*: it is a different technology.

Press `F5` once to check that the default site opens.

### Step 2 · Install Entity Framework

**Tools → NuGet Package Manager → Package Manager Console**, then:

```powershell
Install-Package EntityFramework
```

### Step 3 · Create the models

Add two classes in the `Models` folder. Each property becomes a column.

**`Models/Department.cs`**

```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalaryManagement.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 10, ErrorMessage = "Please enter a size of more than 10 characters")]
        public string Description { get; set; }

        public virtual ICollection<Employee> Employees { get; set; }
    }
}
```

**`Models/Employee.cs`**

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalaryManagement.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 10)]
        public string LastName { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 10)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(60, MinimumLength = 3)]
        public string JobTitle { get; set; }

        [DataType(DataType.Currency)]
        public double Salary { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [DataType(DataType.PhoneNumber)]
        public int Phone { get; set; }

        [ForeignKey("Department")]
        public int DepartmentId { get; set; }

        public virtual Department Department { get; set; }
    }
}
```

| Annotation | Effect |
|---|---|
| `[Required]` | the field cannot be empty |
| `[StringLength(max, MinimumLength = min)]` | limits the length, with a custom message if you add `ErrorMessage` |
| `[DataType(…)]` | tells Razor how to display and edit the value (currency, date, email, phone) |
| `[ForeignKey("Department")]` | links `DepartmentId` to the `Department` navigation property |

### Step 4 · Create the database context

**`Models/EmployeeContext.cs`**

```csharp
using System.Data.Entity;

namespace SalaryManagement.Models
{
    public class EmployeeContext : DbContext
    {
        public EmployeeContext() : base("name=DefaultConnection") { }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
    }
}
```

The constructor receives the **name** of the connection string. Each `DbSet<T>` becomes a table.

### Step 5 · Add the connection string

Paste the `<connectionStrings>` block from [Connection string](#connection-string) into `Web.config`, just under `<configuration>`.

Build the project (`Ctrl + Shift + B`) and fix any error.

### Step 6 · Enable migrations

In the Package Manager Console:

```powershell
Enable-Migrations
```

Open the generated `Migrations/Configuration.cs` and enable automatic migrations:

```csharp
public Configuration()
{
    AutomaticMigrationsEnabled = true;
    AutomaticMigrationDataLossAllowed = true;
}
```

Then make the database update itself at start-up, in `Global.asax.cs`, at the top of `Application_Start`:

```csharp
Database.SetInitializer(new MigrateDatabaseToLatestVersion<EmployeeContext, Configuration>());
```

Create the first migration and the database:

```powershell
Add-Migration InitialCreate
Update-Database
```

Open **SQL Server Object Explorer**, expand `(localdb)\MSSQLLocalDB`, and check that the database contains the tables `Departments` and `Employees`.

### Step 7 · Generate the controllers and views

Right-click the `Controllers` folder → **Add → Controller… → MVC 5 Controller with views, using Entity Framework**.

| Field | Value |
|---|---|
| Model class | `Employee` |
| Data context class | `EmployeeContext` |
| Controller name | `EmployeeController` |

Do the same for `Department`. For each model Visual Studio creates a controller and five views: `Index`, `Create`, `Edit`, `Details` and `Delete`.

### Step 8 · Add the menu

In `Views/Shared/_Layout.cshtml`, add the links:

```csharp
<li>@Html.ActionLink("Departments", "Index", "Department", new { area = "" }, new { @class = "nav-link" })</li>
<li>@Html.ActionLink("Employees", "Index", "Employee", new { area = "" }, new { @class = "nav-link" })</li>
```

### Step 9 · Test the validation messages

Open **Departments → Create New** and enter a description shorter than 10 characters. The data annotations are used for **two things**: configuring the database and validating the form.

The link between the error message and the page is made by this Razor helper in the `Create` view:

```csharp
@Html.ValidationMessageFor(model => model.Description, "Required", new { @class = "text-danger" })
```

> 📝 The second argument (`"Required"`) is a message **replacement**. See [Known limitations](#-known-limitations).

### Step 10 · Display the department instead of its id

By default the employee list shows `DepartmentId`. To show the description:

1. **Load the related department** in the `Index` action with `Include`:

```csharp
var employees = db.Employees.Include(s => s.Department);
```

2. **Change the view** (`Views/Employee/Index.cshtml`). The header and the cell become:

```csharp
<th>@Html.DisplayName("Department")</th>
...
<td>@Html.DisplayFor(modelItem => item.Department.Description)</td>
```

Do the same in the `Details` action (with `Include`) and the `Details` view (`model.Department.Description`).

> Without `Include`, `employee.Department` would be `null`, because Entity Framework does not load related data automatically.

### Step 11 · Add a drop-down list of departments

In `EmployeeController`, load the departments in the `Create` action and send them to the view with `ViewBag`:

```csharp
public ActionResult Create()
{
    ViewBag.DepartmentList = new SelectList(db.Departments, "Id", "Description");
    return View();
}
```

`SelectList(items, valueField, textField, selectedValue)`. In the `Edit` action, add the **fourth parameter** so the employee's current department is pre-selected:

```csharp
ViewBag.DepartmentList = new SelectList(db.Departments, "Id", "Description", employee.DepartmentId);
```

In the `Create` and `Edit` views, display the list:

```csharp
@Html.DropDownList("DepartmentList")
```

> ⚠️ **Read this before you rely on it.** `@Html.DropDownList("DepartmentList")` produces `<select name="DepartmentList">`. The form therefore posts a field called `DepartmentList`, while the model expects `DepartmentId`. As a result the department is **not** bound and saving fails. To make saving work, name the field after the model property:
>
> ```csharp
> @Html.DropDownList("DepartmentId", (SelectList)ViewBag.DepartmentList, "-- Select a department --")
> ```
>
> The code in this repository keeps the first form. See [Known limitations](#-known-limitations).

### Step 12 · Add the search form

**In the `Index` action:**

```csharp
public ActionResult Index(string employeeLastName, int? departmentId)
{
    var employees = db.Employees.Include(s => s.Department);

    if (!string.IsNullOrWhiteSpace(employeeLastName))
        employees = employees.Where(s => s.LastName.Contains(employeeLastName));

    if (departmentId.HasValue && departmentId.Value > 0)
        employees = employees.Where(s => s.DepartmentId == departmentId.Value);

    ViewBag.DepartmentFilterList = new SelectList(db.Departments, "Id", "Description", departmentId);
    return View(employees.ToList());
}
```

**In `Views/Employee/Index.cshtml`:**

```csharp
@using (Html.BeginForm())
{
    <p>
        Employee last name: @Html.TextBox("EmployeeLastName")
        Department: @Html.DropDownList("departmentId", (SelectList)ViewBag.DepartmentFilterList, "All")
        <input type="submit" value="Search" />
    </p>
}
```

The filters are added one by one on the same query, and **only one SQL query** is sent when `ToList()` runs. `Contains` becomes `LIKE '%text%'`.

### Step 13 · Test everything

| # | Test | Expected result |
|---|---|---|
| 1 | Create two departments (descriptions of at least 10 characters) | they appear in the list |
| 2 | Create an employee | the list shows the **department description** |
| 3 | Open the employee's details | the department description is shown |
| 4 | Edit an employee | the current department is pre-selected |
| 5 | Search by last name | only matching employees remain |
| 6 | Search by department | only that department's employees remain |

🎉 **Congratulations**, you have rebuilt the project.

---

## 🚧 Known limitations

This project follows the course material literally, and testing it showed some behaviours that are worth knowing. Being clear about them is part of good engineering.

| | Limitation | Why it happens | Fix |
|---|---|---|---|
| 💾 | **Creating or editing an employee fails** with a foreign key error | `@Html.DropDownList("DepartmentList")` posts a field named `DepartmentList`, so `DepartmentId` stays at `0` | Use `@Html.DropDownList("DepartmentId", (SelectList)ViewBag.DepartmentList, "-- Select a department --")` in the `Create` and `Edit` views |
| 📅 | **The date of birth appears empty in the edit form** | The model has no `[DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]`, and an HTML date input needs the ISO format | Add that attribute to `DateOfBirth` |
| 💬 | **The department error message reads "Required"** instead of the annotation message | The second argument of `ValidationMessageFor` replaces the message of the data annotation | Pass an empty string `""`, or remove the argument |
| ☎️ | `Phone` is an `int` | A phone number is not a number: leading zeros are lost | Use a `string` with a `[Phone]` or regular expression validation |
| ♻️ | `AutomaticMigrationDataLossAllowed = true` | Convenient for learning but dangerous in production | Use explicit migrations and set it to `false` |
| 🧪 | No automated tests and no seed data | | Add a `Seed` method in `Configuration.cs` and unit tests |

---

## 🔧 Troubleshooting

<details>
<summary><b>❌ The page does not open, or IIS Express shows an error</b></summary>

Make sure the solution is opened from its **current folder**. If you moved or renamed the project, delete the hidden `.vs` folder next to the solution and reopen it: Visual Studio rebuilds its IIS Express settings.

</details>

<details>
<summary><b>❌ "Cannot attach the file … as database"</b></summary>

LocalDB is not available. Run `sqllocaldb info` to list the instances and `sqllocaldb start MSSQLLocalDB` to start it.

</details>

<details>
<summary><b>❌ "The model backing the context has changed since the database was created"</b></summary>

You changed a model after the database was created. Run `Add-Migration <Name>` then `Update-Database`, or keep `AutomaticMigrationsEnabled = true` as in `Configuration.cs`.

</details>

<details>
<summary><b>❌ "Multiple types were found that match the controller named …"</b></summary>

An old `.dll` from a previous build is still in `bin`. Close Visual Studio, delete the `bin` and `obj` folders, and rebuild.

</details>

<details>
<summary><b>❌ NuGet packages are missing</b></summary>

Right-click the solution → **Restore NuGet Packages**, then rebuild.

</details>

<details>
<summary><b>❌ The department drop-down list is empty</b></summary>

You must create at least one department first, and the `ViewBag.DepartmentList` must be set in **both** the `Create` and `Edit` actions.

</details>

---

## 👤 Author

**Youssef Lagmouch**

<div align="center">

<sub>Built with ASP.NET MVC 5 and Entity Framework 6</sub>

</div>
