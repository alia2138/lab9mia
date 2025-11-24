using FluentValidation;
using FoodDeliveryAPI.Models;

namespace FoodDeliveryAPI.Validators
{
    public class OrderValidator : AbstractValidator<Order>
    {
        public OrderValidator()
        {
            RuleFor(o => o.UserId).GreaterThan(0).WithMessage("UserId must be positive");
            RuleFor(o => o.RestaurantId).GreaterThan(0).WithMessage("RestaurantId must be positive");
            RuleFor(o => o.Items).NotEmpty().WithMessage("Items are required");
            RuleFor(o => o.Status).IsInEnum().WithMessage("Invalid status");
        }
    }
}