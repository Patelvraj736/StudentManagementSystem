# Reflection — Student Management System

## Overview

A .NET 10 console application built using Clean Architecture principles. The system manages student records with full CRUD operations across five layers: Domain, Application, Infrastructure, Console, and Tests. Patterns applied include Generic Repository, Unit of Work, Dependency Injection, and FluentValidation.

---

## Where Claude Helped

- **Scaffolding speed** — Generated all boilerplate (interfaces, repositories, service layer, DI registration) consistently and quickly without drift between layers.
- **Pattern enforcement** — Automatically respected Clean Architecture boundaries (e.g., no Domain → Infrastructure dependency, Application contracts only reference interfaces).
- **Generic Repository** — Used reflection to resolve the correct `List<T>` property from `AppDbContext` at construction time, avoiding the need for EF Core while keeping the generic abstraction clean.
- **FluentValidation setup** — Added the NuGet package, wired it up in DI, and wrote the validator correctly against the `AbstractValidator<T>` base in one step.
- **Test coverage** — Produced 16 xUnit tests covering happy path, negative path, and edge cases using Moq for `IUnitOfWork` and `IStudentRepository`.

---

## Corrections Made

- **`AddAsync_InvalidEmail_ThrowsValidationException`** — Initially asserted `FluentValidation.ValidationException`. The actual exception is `ArgumentException` because the `Student` constructor validates the email before `StudentService` ever reaches the FluentValidation call. The test assertion was corrected to `ArgumentException` after the first test run revealed the mismatch.

---

## Lessons Learned

- **Guard clauses in the domain entity take precedence over service-layer validation.** When the `Student` constructor throws on invalid input, the validator in `StudentService` is never reached. Either the constructor should be permissive and let the service validate, or tests must assert the domain exception — not the application-layer one.
- **`SaveChangesAsync` is a no-op with an in-memory list.** This is intentional for the scope of this project, but in a production scenario backed by a real database this method would flush a transaction. The abstraction is already in place to swap implementations without touching the service layer.
- **Reflection-based generic repository is fragile.** Resolving `List<T>` via `typeof(AppDbContext).GetProperties()` works for this project but breaks silently if the property type changes or a second `List<T>` is added. An explicit interface or abstract base on `AppDbContext` would be safer at scale.
- **DI extension methods per layer keep `Program.cs` clean.** Splitting `AddInfrastructure()` and `AddApplication()` into separate extension methods makes the composition root readable and keeps each layer responsible for its own registrations.
