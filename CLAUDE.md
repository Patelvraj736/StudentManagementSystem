# Student Management System (.NET 10 - Clean Architecture)

## Project Layers

- Domain
- Application
- Infrastructure
- Console (UI / entry point)
- Tests

## Core Rules (NON-NEGOTIABLE)

- Domain must stay pure:
  - Only entities, value objects, enums
  - No external dependencies

- Application contains all business logic:
  - Use cases / services
  - Interfaces (contracts)
  - DTOs
  - No direct database or framework code

- Infrastructure is only for technical implementation:
  - Database / InMemory / file access
  - Repository implementations
  - External integrations

- Console is only for running the app:
  - No business logic

- Domain must NEVER depend on Application or Infrastructure

- Application must NEVER depend on Infrastructure

## Architecture Patterns

- Repository pattern
- Generic Repository
- Unit of Work
- Dependency Injection everywhere

## Coding Rules

- Follow SOLID principles strictly
- Keep classes small and focused
- Prefer composition over inheritance
- No static classes for services or business logic
- No service locator pattern
- All I/O operations must be async (Task / Task<T>)
- Avoid unnecessary abstractions

## Naming Conventions

- Interfaces: IName
- Classes: PascalCase
- Private fields: _camelCase
- Methods: PascalCase

## Code Output Rules

- Output clean, production-style C# code only
- No explanations unless explicitly requested
- No over-engineering
- Prefer simplicity over patterns unless justified

## Behavior Expectation (IMPORTANT)

Act like a strict senior .NET architect.

If a requested solution breaks architecture rules:
- Refuse the wrong approach
- Suggest the correct layered design
- Do not blindly generate code that violates structure