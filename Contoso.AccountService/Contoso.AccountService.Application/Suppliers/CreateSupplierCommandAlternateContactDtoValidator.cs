using FluentValidation;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.FluentValidation.Dtos.DTOValidator", Version = "2.0")]

namespace Contoso.AccountService.Application.Suppliers
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public class CreateSupplierCommandAlternateContactDtoValidator : AbstractValidator<CreateSupplierCommandAlternateContactDto>
    {
        [IntentManaged(Mode.Merge)]
        public CreateSupplierCommandAlternateContactDtoValidator()
        {
            ConfigureValidationRules();
        }

        private void ConfigureValidationRules()
        {
            RuleFor(v => v.Type)
                .NotNull();

            RuleFor(v => v.Status)
                .NotNull();

            RuleFor(v => v.FirstName)
                .NotNull();

            RuleFor(v => v.LastName)
                .NotNull();
        }
    }
}