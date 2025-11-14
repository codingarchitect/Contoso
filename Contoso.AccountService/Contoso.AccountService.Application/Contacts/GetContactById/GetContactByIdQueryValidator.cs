using FluentValidation;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.FluentValidation.QueryValidator", Version = "2.0")]

namespace Contoso.AccountService.Application.Contacts.GetContactById
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public class GetContactByIdQueryValidator : AbstractValidator<GetContactByIdQuery>
    {
        [IntentManaged(Mode.Merge)]
        public GetContactByIdQueryValidator()
        {
            ConfigureValidationRules();
        }

        private void ConfigureValidationRules()
        {
            // Implement custom validation logic here if required
        }
    }
}