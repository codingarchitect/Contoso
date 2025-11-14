using Contoso.AccountService.Application.Common.Interfaces;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.CommandModels", Version = "1.0")]

namespace Contoso.AccountService.Application.Suppliers.UpdateSupplier
{
    public class UpdateSupplierCommand : IRequest, ICommand
    {
        public UpdateSupplierCommand(Guid id,
            string type,
            string status,
            string? name,
            Guid? primaryContactId,
            Guid? alternateContactId,
            UpdateSupplierCommandAlternateContactDto? alternateContact,
            UpdateSupplierCommandAlternateContactDto? primarytContact)
        {
            Id = id;
            Type = type;
            Status = status;
            Name = name;
            PrimaryContactId = primaryContactId;
            AlternateContactId = alternateContactId;
            AlternateContact = alternateContact;
            PrimarytContact = primarytContact;
        }

        public Guid Id { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public string? Name { get; set; }
        public Guid? PrimaryContactId { get; set; }
        public Guid? AlternateContactId { get; set; }
        public UpdateSupplierCommandAlternateContactDto? AlternateContact { get; set; }
        public UpdateSupplierCommandAlternateContactDto? PrimarytContact { get; set; }
    }
}