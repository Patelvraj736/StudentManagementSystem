# PROMPTS.md — Student Management System

## 1. Student Entity

**Role:** .NET Developer  
**Context:** Student Management System Domain Layer  
**Task:** Create Student entity class.  
**Format:** Code only.  
**Constraints:**
- Id must be Guid
- Name required
- Email should validated format
- Grade should between 0 and 100
- Encapsulation required
- Use constructor-based initialization

## 2. AppDbContext

**Role:** .NET Developer  
**Context:** Student entity exists.  
**Task:** Create AppDbContext.  
**Format:** Code only.  
**Constraints:**
- Store students in: `List<Student>`
- No EF Core.

## 3. IRepository

**Role:** .NET Developer  
**Context:** AppDbContext created.  
**Task:** Create `IRepository<T>`.  
**Format:** Code only.  
**Constraints:**  
Methods:
- `AddAsync`
- `GetAllAsync`
- `GetByIdAsync`
- `DeleteAsync`

## 4. GenericRepository

**Role:** .NET Developer  
**Context:** IRepository created.  
**Task:** Create `GenericRepository<T>`.  
**Format:** Code only.  
**Constraints:**
- Use AppDbContext.
- Implement `IRepository<T>`.

## 5. IStudentRepository

**Role:** .NET Developer  
**Context:** Generic repository completed.  
**Task:** Create `IStudentRepository`.  
**Format:** Code only.  
**Constraints:**
- Inherit `IRepository<Student>`.


## 6. StudentRepository

**Role:** .NET Developer  
**Context:** IStudentRepository Created.  
**Task:** Create `StudentRepository`.  
**Format:** Code only.  
**Constraints:**
- Inherit `GenericRepository<Student>`.

## 7. IUnitOfWork

**Role:** .NET Developer  
**Context:** Repositories completed.  
**Task:** Create `IUnitOfWork`.  
**Format:** Code only.  
**Constraints:**  
Expose:
- `IStudentRepository Students`
- `SaveChanges`

## 8. UnitOfWork

**Role:** .NET Developer  
**Context:** IUnitOfWork created.  
**Task:** Create `UnitOfWork`.  
**Format:** Code only.  
**Constraints:**
- Use AppDbContext.
- Implement: `IStudentRepository Students`, `SaveChanges`

## 9. StudentValidator (FluentValidation)

**Role:** .NET Developer  
**Context:** UnitOfWork Done.  
**Task:** Create FluentValidation class `StudentValidator`.  
**Format:** Code only.  
**Constraints:**
- Validate: Name, Email, Grade 0–100

## 10. IStudentService

**Role:** .NET Developer  
**Context:** Validation created.  
**Task:** Create `IStudentService`.  
**Format:** Code only.  
**Constraints:**  
Methods:
- `AddAsync`
- `GetAllAsync`
- `GetByIdAsync`
- `UpdateGradeAsync`
- `DeleteAsync`

## 11. StudentService

**Role:** .NET Developer  
**Context:** IStudentService created.  
**Task:** Create `StudentService`.  
**Format:** Code only.  
**Constraints:**
- Use: `IUnitOfWork`, `StudentValidator`
- Implement: `IStudentService`

## 12. Dependency Injection

**Role:** .NET Developer  
**Context:** Services created.  
**Task:** Create Dependency Injection registration.  
**Format:** Code only.  
**Constraints:**  
Register:
- `AppDbContext`
- Repositories
- `UnitOfWork`
- `StudentService`

## 13. Program.cs

**Role:** .NET Developer  
**Context:** Dependency Injection completed.  
**Task:** Create `Program.cs`.  
**Format:** Code only.  
**Constraints:**  
Menu:
1. Add Student
2. Get All Students
3. Get Student By Id
4. Update Grade
5. Delete Student
6. Exit

- Use DI.
- No business logic.

## 14. StudentService Unit Tests

**Role:** Senior Test Engineer  
**Context:** Application completed.  
**Task:** Create StudentService tests. Cover happy path, negative path, edge cases. At least 5 unit tests.  
**Format:** Code only.  
**Constraints:**
- Do not modify the original method
- Use Moq only if dependencies exist
- Ensure full test coverage

## 15. Reflection.md

**Role:** .NET Developer  
**Context:** Project completed.  
**Task:** Create `Reflection.md`.  
**Format:** Markdown.  
**Constraints:**
- Overview
- Where Claude Helped
- Corrections Made
- Lessons Learned

