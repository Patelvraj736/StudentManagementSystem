using FluentValidation;
using StudentManagement.Domain.Entities;

namespace StudentManagement.Application.Validators;

public class StudentValidator : AbstractValidator<Student>
{
    public StudentValidator()
    {
        RuleFor(s => s.Name)
            .NotEmpty().WithMessage("Name is required.");

        RuleFor(s => s.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("A valid email address is required.");

        RuleFor(s => s.Grade)
            .InclusiveBetween(0, 100).WithMessage("Grade must be between 0 and 100.");
    }
}
