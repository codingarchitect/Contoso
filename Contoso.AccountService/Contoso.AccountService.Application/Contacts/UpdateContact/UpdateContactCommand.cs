using Contoso.AccountService.Application.Common.Interfaces;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.CommandModels", Version = "1.0")]

namespace Contoso.AccountService.Application.Contacts.UpdateContact
{
    public class UpdateContactCommand : IRequest, ICommand
    {
        public UpdateContactCommand(Guid id,
            string type,
            string status,
            string? title,
            string? role,
            string firstName,
            string lastName,
            string? displayName)
        {
            Id = id;
            Type = type;
            Status = status;
            Title = title;
            Role = role;
            FirstName = firstName;
            LastName = lastName;
            DisplayName = displayName;
        }

        public Guid Id { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public string? Title { get; set; }
        public string? Role { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? DisplayName { get; set; }
    }
}