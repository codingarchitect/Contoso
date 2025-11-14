using Contoso.AccountService.Application.Common.Interfaces;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.CommandModels", Version = "1.0")]

namespace Contoso.AccountService.Application.Contacts.CreateContact
{
    public class CreateContactCommand : IRequest<Guid>, ICommand
    {
        public CreateContactCommand(string type,
            string status,
            string? title,
            string? role,
            string firstName,
            string lastName,
            string? displayName)
        {
            Type = type;
            Status = status;
            Title = title;
            Role = role;
            FirstName = firstName;
            LastName = lastName;
            DisplayName = displayName;
        }

        public string Type { get; set; }
        public string Status { get; set; }
        public string? Title { get; set; }
        public string? Role { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? DisplayName { get; set; }
    }
}