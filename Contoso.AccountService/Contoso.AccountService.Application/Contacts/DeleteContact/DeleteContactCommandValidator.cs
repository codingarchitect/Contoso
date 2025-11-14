using FluentValidation;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.FluentValidation.CommandValidator", Version = "2.0")]

namespace Contoso.AccountService.Application.Contacts.DeleteContact
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public class DeleteContactCommandValidator : AbstractValidator<DeleteContactCommand>
    {
        [IntentManaged(Mode.Merge)]
        public DeleteContactCommandValidator()
        {
            ConfigureValidationRules();
        }

        private void ConfigureValidationRules()
        {
            // Implement custom validation logic here if required
        }
    }
}