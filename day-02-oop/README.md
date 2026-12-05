# Day 02 — Advanced C# & Object-Oriented Programming

## Overview

This project is part of my independent 20-day software engineering learning journey. Day 2 focuses on applying object-oriented programming principles in C# by extending the Employee Management domain into a small, structured application.

The emphasis is on understanding not only how to use C# features, but also why they matter when designing maintainable applications.

## What I Practiced

- Classes, objects, and reference semantics
- Constructors, constructor overloading, and constructor chaining
- Encapsulation, access modifiers, and properties
- Input validation and exception handling
- Inheritance and base-class constructor calls
- Abstract classes and abstract methods
- Interfaces and interface implementation
- Compile-time and runtime polymorphism
- Method overriding with `virtual` and `override`
- Static members and constants
- Composition versus inheritance
- Introductory SOLID principles
- Collections and LINQ

## Application Features

- Model different employee types using inheritance.
- Calculate salaries using polymorphic behavior.
- Calculate manager compensation using a team-size allowance.
- Implement shared payment behavior through `IPayable`.
- Add employees while preventing duplicate IDs.
- Retrieve all employees or search by ID.
- Filter employees by salary threshold or department.
- Calculate total payroll and average salary.

## Project Structure

```text
EmployeeManagement/
├── Interfaces/
│   └── IPayable.cs
├── Models/
│   ├── Employee.cs
│   ├── FullTimeEmployee.cs
│   ├── ContractEmployee.cs
│   └── Manager.cs
├── Services/
│   └── EmployeeService.cs
└── Program.cs
```

## Technologies

- C#
- .NET
- Visual Studio Code
- Git and GitHub

## Run the Project

```bash
dotnet restore
dotnet build
dotnet run
```

## Learning Outcomes

- Applied object-oriented programming principles in a practical C# application.
- Used abstraction, encapsulation, inheritance, and polymorphism.
- Designed interfaces to represent shared capabilities.
- Practiced validation and appropriate exception handling.
- Used LINQ for searching, filtering, and payroll calculations.
- Organized application logic into models, interfaces, and services.

## Next Steps

- Add automated unit tests for salary calculations and employee validation.
- Improve input handling and edge-case coverage.
- Explore dependency injection and application architecture in upcoming exercises.

---

*Part of my independent 20-day software engineering learning journey.*
