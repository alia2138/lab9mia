using FluentValidation;
using FoodDeliveryAPI.Models;
using System.Text.RegularExpressions;

namespace FoodDeliveryAPI.Validators
{
    public class UserValidator : AbstractValidator<User>
    {
        public UserValidator()
        {
            RuleFor(u => u.Name)
                .NotEmpty().WithMessage("Name is required")
                .MinimumLength(3).WithMessage("Name must be at least 3 characters");

            RuleFor(u => u.Email)
                .NotEmpty().WithMessage("Email is required")
                .Must(email => Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase))
                .WithMessage("Invalid email format");

            RuleFor(u => u.Phone)
                .NotEmpty().WithMessage("Phone is required")
                .Length(10).WithMessage("Phone must be 10 digits");
        }
    }
}
