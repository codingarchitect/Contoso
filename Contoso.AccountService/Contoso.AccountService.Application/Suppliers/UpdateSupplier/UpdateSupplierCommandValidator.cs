using Contoso.AccountService.Application.Common.Validation;
using FluentValidation;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.FluentValidation.CommandValidator", Version = "2.0")]

namespace Contoso.AccountService.Application.Suppliers.UpdateSupplier
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public class UpdateSupplierCommandValidator : AbstractValidator<UpdateSupplierCommand>
    {
        [IntentManaged(Mode.Merge)]
        public UpdateSupplierCommandValidator(IValidatorProvider provider)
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
                .SetValidator(provider.GetValidator<UpdateSupplierCommandAlternateContactDto>()!);

            RuleFor(v => v.PrimarytContact)
                .SetValidator(provider.GetValidator<UpdateSupplierCommandAlternateContactDto>()!);
        }
    }
}