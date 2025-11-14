using FluentValidation;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.FluentValidation.CommandValidator", Version = "2.0")]

namespace Contoso.AccountService.Application.Contacts.UpdateContact
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public class UpdateContactCommandValidator : AbstractValidator<UpdateContactCommand>
    {
        [IntentManaged(Mode.Merge)]
        public UpdateContactCommandValidator()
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