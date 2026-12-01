using FluentValidation;

namespace GymWorkoutManager.Classes
{
    // En medlem i gymmet
    public class Member
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // Text, inte int: nollan först och tecken som + och - ska bevaras
        public string PhoneNumber { get; set; } = string.Empty;

        public int Age { get; set; }

        // Text av samma anledning
        public string SocialSecurity { get; set; } = string.Empty;

        public List<Workout> Workouts { get; set; } = new();
    }

    // Reglerna för en medlem
    public class MemberValidator : AbstractValidator<Member>
    {
        public MemberValidator()
        {
            RuleFor(m => m.FirstName)
                .NotEmpty().WithMessage("First name can not be empty.")
                .MaximumLength(50);

            RuleFor(m => m.LastName)
                .NotEmpty().WithMessage("Last name can not be empty.")
                .MaximumLength(50);

            RuleFor(m => m.Email)
                .NotEmpty().WithMessage("Email can not be empty.")
                .EmailAddress().WithMessage("'{PropertyValue}' is not a valid email address.");

            // Funkar 070-123 45 67, 0701234567 och +46701234567
            RuleFor(m => m.PhoneNumber)
                .NotEmpty().WithMessage("Phone number can not be empty.")
                .Matches(@"^(\+46|0)7\d[- ]?\d{3}[ -]?\d{2}[ -]?\d{2}$")
                .WithMessage("Enter a Swedish mobile number, for example 070-123 45 67.");

            RuleFor(m => m.Age)
                .InclusiveBetween(16, 120)
                .WithMessage("Age must be between 16 and 120.");

            // Kontrollerar bara formatet (10 siffror, med eller utan bindestreck)
            RuleFor(m => m.SocialSecurity)
                .NotEmpty().WithMessage("Social security number can not be empty.")
                .Matches(@"^\d{6}[-+]?\d{4}$")
                .WithMessage("Use the format YYMMDD-NNNN.");
        }
    }
}