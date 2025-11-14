using Contoso.AccountService.Application.Common.Interfaces;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.CommandModels", Version = "1.0")]

namespace Contoso.AccountService.Application.Customers.UpdateCustomer
{
    public class UpdateCustomerCommand : IRequest, ICommand
    {
        public UpdateCustomerCommand(Guid id,
            string type,
            string status,
            string? name,
            Guid? primaryContactId,
            Guid? alternateContactId,
            UpdateCustomerCommandAlternateContactDto? alternateContact,
            UpdateCustomerCommandAlternateContactDto? primaryContact)
        {
            Id = id;
            Type = type;
            Status = status;
            Name = name;
            PrimaryContactId = primaryContactId;
            AlternateContactId = alternateContactId;
            AlternateContact = alternateContact;
            PrimaryContact = primaryContact;
        }

        public Guid Id { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public string? Name { get; set; }
        public Guid? PrimaryContactId { get; set; }
        public Guid? AlternateContactId { get; set; }
        public UpdateCustomerCommandAlternateContactDto? AlternateContact { get; set; }
        public UpdateCustomerCommandAlternateContactDto? PrimaryContact { get; set; }
    }
}