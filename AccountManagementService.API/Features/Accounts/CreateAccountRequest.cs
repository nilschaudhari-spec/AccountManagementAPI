using AccountManagementService.CrossCutting.Attributes;
using FluentValidation;

namespace AccountManagementService.API.Features.Accounts
{
    public class CreateAccountRequest
    {
        [Sensitive] public string HolderName { get; set; } = string.Empty;
        [Sensitive] public decimal OpeningBalance { get; set; }
    }

    public class CreateAccountRequestValidator : AbstractValidator<CreateAccountRequest>
    {
        public CreateAccountRequestValidator()
        {
            // Whitelist (letters, spaces, . ' -) rather than blacklist bad characters.
            RuleFor(x => x.HolderName)
                .NotEmpty()
                .Length(2, 100)
                .Matches(@"\A[\p{L}][\p{L}\p{M} .'\-]*\z").WithMessage("Holder name contains invalid characters.");

            RuleFor(x => x.OpeningBalance)
                .InclusiveBetween(0m, 1_000_000_000m)
                .PrecisionScale(18, 2, ignoreTrailingZeros: true);
        }
    }
}
