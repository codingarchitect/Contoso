using Contoso.AccountService.Application.Common.Validation;
using FluentValidation;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.FluentValidation.CommandValidator", Version = "2.0")]

namespace Contoso.AccountService.Application.Suppliers.CreateSupplier
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public class CreateSupplierCommandValidator : AbstractValidator<CreateSupplierCommand>
    {
        [IntentManaged(Mode.Merge)]
        public CreateSupplierCommandValidator(IValidatorProvider provider)
        {
            ConfigureValidationRules(provider);
        }

        private void ConfigureValidationRules(IValidatorProvider provider)
        {
            RuleFor(v => v.Type)
                .NotNull();

            RuleFor(v => v.Status)
                .NotNull();

            RuleFor(v => v.AlternateContact)
                .SetValidator(provider.GetValidator<CreateSupplierCommandAlternateContactDto>()!);

            RuleFor(v => v.PrimarytContact)
                .SetValidator(provider.GetValidator<CreateSupplierCommandAlternateContactDto>()!);
        }
    }
}