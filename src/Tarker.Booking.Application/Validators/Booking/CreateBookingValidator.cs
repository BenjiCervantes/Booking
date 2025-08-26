using FluentValidation;
using Tarker.Booking.Application.DataBase.Bookings.Commands.CreateBooking;

namespace Tarker.Booking.Application.Validators.Booking
{
    public class CreateBookingValidator : AbstractValidator<CreateBookingModel>
    {
        public CreateBookingValidator()
        {
            RuleFor(b => b.Code)
                .NotNull()
                .NotEmpty()
                .Length(8);
            RuleFor(b => b.Type)
                .NotEmpty()
                .NotNull()
                .MaximumLength(50);
            RuleFor(b => b.CustomerId)
                .NotNull()
                .GreaterThan(0);
            RuleFor(b => b.UserId)
                .NotNull()
                .GreaterThan(0);
        }
    }
}
