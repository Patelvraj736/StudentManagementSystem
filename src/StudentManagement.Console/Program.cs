using Microsoft.Extensions.DependencyInjection;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Entities;
using StudentManagement.Infrastructure;

var services = new ServiceCollection()
    .AddInfrastructure()
    .AddApplication()
    .BuildServiceProvider();

var studentService = services.GetRequiredService<IStudentService>();

while (true)
{
    Console.WriteLine("\n=== Student Management System ===");
    Console.WriteLine("1. Add Student");
    Console.WriteLine("2. Get All Students");
    Console.WriteLine("3. Get Student By Id");
    Console.WriteLine("4. Update Grade");
    Console.WriteLine("5. Delete Student");
    Console.WriteLine("6. Exit");
    Console.Write("Select an option: ");

    var option = Console.ReadLine();

    switch (option)
    {
        case "1":
            Console.Write("Name: ");
            var name = Console.ReadLine()!;
            Console.Write("Email: ");
            var email = Console.ReadLine()!;
            Console.Write("Grade: ");
            var grade = double.Parse(Console.ReadLine()!);

            var student = new Student(name, email, grade);
            await studentService.AddAsync(student);
            Console.WriteLine("Student added successfully.");
            break;

        case "2":
            var students = await studentService.GetAllAsync();
            foreach (var s in students)
                Console.WriteLine($"[{s.Id}] {s.Name} | {s.Email} | Grade: {s.Grade}");
            break;

        case "3":
            Console.Write("Student Id: ");
            var getId = Guid.Parse(Console.ReadLine()!);
            var found = await studentService.GetByIdAsync(getId);
            if (found is null)
                Console.WriteLine("Student not found.");
            else
                Console.WriteLine($"[{found.Id}] {found.Name} | {found.Email} | Grade: {found.Grade}");
            break;

        case "4":
            Console.Write("Student Id: ");
            var updateId = Guid.Parse(Console.ReadLine()!);
            Console.Write("New Grade: ");
            var newGrade = double.Parse(Console.ReadLine()!);
            await studentService.UpdateGradeAsync(updateId, newGrade);
            Console.WriteLine("Grade updated successfully.");
            break;

        case "5":
            Console.Write("Student Id: ");
            var deleteId = Guid.Parse(Console.ReadLine()!);
            await studentService.DeleteAsync(deleteId);
            Console.WriteLine("Student deleted successfully.");
            break;

        case "6":
            return;

        default:
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }
}
