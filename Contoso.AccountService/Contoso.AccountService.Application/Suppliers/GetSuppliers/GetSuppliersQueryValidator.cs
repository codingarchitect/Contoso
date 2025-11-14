using FluentValidation;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.FluentValidation.QueryValidator", Version = "2.0")]

namespace Contoso.AccountService.Application.Suppliers.GetSuppliers
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public class GetSuppliersQueryValidator : AbstractValidator<GetSuppliersQuery>
    {
        [IntentManaged(Mode.Merge)]
        public GetSuppliersQueryValidator()
        {
            ConfigureValidationRules();
        }

        private void ConfigureValidationRules()
        {
            // Implement custom validation logic here if required
        }
    }
}