# 📚 Library Management API

A production-ready **ASP.NET Core Web API** project demonstrating clean architecture principles, RESTful API design, SQL Server integration, and unit testing.

This project is designed to showcase **real-world backend development skills** for **job applications and remote positions**.

---

## 👨‍💻 About the Project

The **Library Management API** is a backend service that provides full CRUD operations for managing books.  
It focuses on **clean code**, **testability**, and **best practices** commonly used in professional .NET teams.

---

## 🚀 Key Highlights

- ASP.NET Core Web API (.NET 8)
- SQL Server + Entity Framework Core
- Repository Pattern
- DTO-based API contracts
- Identity Primary Keys
- Validation with Data Annotations
- Swagger / OpenAPI documentation
- Unit Testing with xUnit & Moq
- Dependency Injection
- Clean and maintainable structure

---

## 🧠 Technical Skills Demonstrated

- RESTful API design
- Separation of Concerns
- SOLID principles
- Over-posting prevention using DTOs
- Testable architecture
- Mocking dependencies
- Professional project structure

---

## 🏗 Architecture Overview

```text
LibraryApi
│
├── Controllers        → API endpoints
├── Models             → Domain entities (EF Core)
├── DTOs               → API contracts
├── Repositories       → Data access abstraction
├── Data               → DbContext & EF configuration
└── Program.cs         → Application bootstrap
LibraryApi.Tests
└── BooksControllerTests.cs
