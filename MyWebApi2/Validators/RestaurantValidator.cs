using FluentValidation;
using FoodDeliveryAPI.Models;

namespace FoodDeliveryAPI.Validators
{
    public class RestaurantValidator : AbstractValidator<Restaurant>
    {
        public RestaurantValidator()
        {
            RuleFor(r => r.Name)
                .NotEmpty().WithMessage("Name is required")
                .MinimumLength(3).WithMessage("Name must be at least 3 characters");

            RuleFor(r => r.Address)
                .NotEmpty().WithMessage("Address is required");
        }
    }
}
