using Contoso.AccountService.Application.Common.Interfaces;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.CommandModels", Version = "1.0")]

namespace Contoso.AccountService.Application.Customers.CreateCustomer
{
    public class CreateCustomerCommand : IRequest<Guid>, ICommand
    {
        public CreateCustomerCommand(string type,
            string status,
            string? name,
            CreateCustomerCommandAlternateContactDto? alternateContact,
            CreateCustomerCommandAlternateContactDto? primaryContact)
        {
            Type = type;
            Status = status;
            Name = name;
            AlternateContact = alternateContact;
            PrimaryContact = primaryContact;
        }

        public string Type { get; set; }
        public string Status { get; set; }
        public string? Name { get; set; }
        public CreateCustomerCommandAlternateContactDto? AlternateContact { get; set; }
        public CreateCustomerCommandAlternateContactDto? PrimaryContact { get; set; }
    }
}