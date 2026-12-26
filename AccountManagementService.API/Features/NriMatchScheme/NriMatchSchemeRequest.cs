using FluentValidation;

namespace AccountManagementService.API.Features.NriMatchScheme
{
    public class NriMatchSchemeRequest
    {
        public long IcdSerialNo { get; set; }
        public string IcdNriCategoryType { get; set; } = string.Empty;
        public long? IcdNriBaseScheme { get; set; }
        public long IcdNriCurrentScheme { get; set; }
        public string? DelFlag { get; set; }
    }

    public class NriMatchSchemeRequestValidator : AbstractValidator<NriMatchSchemeRequest>
    {
        public NriMatchSchemeRequestValidator()
        {
            RuleFor(x => x.IcdSerialNo).GreaterThan(0);

            RuleFor(x => x.IcdNriCategoryType)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z");

            RuleFor(x => x.IcdNriBaseScheme)
                .GreaterThanOrEqualTo(0)
                .When(x => x.IcdNriBaseScheme.HasValue);

            RuleFor(x => x.IcdNriCurrentScheme).GreaterThanOrEqualTo(0);

            RuleFor(x => x.DelFlag)
                .Matches(@"\A[A-Za-z0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.DelFlag));
        }
    }
}
