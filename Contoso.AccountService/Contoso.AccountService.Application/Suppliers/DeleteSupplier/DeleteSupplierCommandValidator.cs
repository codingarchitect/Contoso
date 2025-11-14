using FluentValidation;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.FluentValidation.CommandValidator", Version = "2.0")]

namespace Contoso.AccountService.Application.Suppliers.DeleteSupplier
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public class DeleteSupplierCommandValidator : AbstractValidator<DeleteSupplierCommand>
    {
        [IntentManaged(Mode.Merge)]
        public DeleteSupplierCommandValidator()
        {
            ConfigureValidationRules();
        }

        private void ConfigureValidationRules()
        {
            // Implement custom validation logic here if required
        }
    }
}