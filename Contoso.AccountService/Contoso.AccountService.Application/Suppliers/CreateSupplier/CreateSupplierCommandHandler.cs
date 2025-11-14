using Contoso.AccountService.Domain.Entities;
using Contoso.AccountService.Domain.Repositories;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.CommandHandler", Version = "2.0")]

namespace Contoso.AccountService.Application.Suppliers.CreateSupplier
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public class CreateSupplierCommandHandler : IRequestHandler<CreateSupplierCommand, Guid>
    {
        private readonly ISupplierRepository _supplierRepository;

        [IntentManaged(Mode.Merge)]
        public CreateSupplierCommandHandler(ISupplierRepository supplierRepository)
        {
            _supplierRepository = supplierRepository;
        }

        [IntentManaged(Mode.Fully, Body = Mode.Fully)]
        public async Task<Guid> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
        {
            var supplier = new Supplier
            {
                Type = request.Type,
                Status = request.Status,
                Name = request.Name,
                PrimaryContactId = request.PrimaryContactId,
                AlternateContactId = request.AlternateContactId,
                PrimarytContact = request.PrimarytContact is not null
                    ? new Contact
                    {
                        Type = request.PrimarytContact.Type,
                        Status = request.PrimarytContact.Status,
                        Title = request.PrimarytContact?.Title,
                        Role = request.PrimarytContact?.Role,
                        FirstName = request.PrimarytContact.FirstName,
                        LastName = request.PrimarytContact.LastName,
                        DisplayName = request.PrimarytContact?.DisplayName
                    }
                    : null,
                AlternateContact = request.AlternateContact is not null
                    ? new Contact
                    {
                        Type = request.AlternateContact.Type,
                        Status = request.AlternateContact.Status,
                        Title = request.AlternateContact?.Title,
                        Role = request.AlternateContact?.Role,
                        FirstName = request.AlternateContact.FirstName,
                        LastName = request.AlternateContact.LastName,
                        DisplayName = request.AlternateContact?.DisplayName
                    }
                    : null
            };

            _supplierRepository.Add(supplier);
            await _supplierRepository.UnitOfWork.SaveChangesAsync(cancellationToken);
            return supplier.Id;
        }
    }
}