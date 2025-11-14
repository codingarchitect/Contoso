using Contoso.AccountService.Domain.Common.Exceptions;
using Contoso.AccountService.Domain.Entities;
using Contoso.AccountService.Domain.Repositories;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.CommandHandler", Version = "2.0")]

namespace Contoso.AccountService.Application.Suppliers.UpdateSupplier
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public class UpdateSupplierCommandHandler : IRequestHandler<UpdateSupplierCommand>
    {
        private readonly ISupplierRepository _supplierRepository;

        [IntentManaged(Mode.Merge)]
        public UpdateSupplierCommandHandler(ISupplierRepository supplierRepository)
        {
            _supplierRepository = supplierRepository;
        }

        [IntentManaged(Mode.Fully, Body = Mode.Fully)]
        public async Task Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
        {
            var supplier = await _supplierRepository.FindByIdAsync(request.Id, cancellationToken);
            if (supplier is null)
            {
                throw new NotFoundException($"Could not find Supplier '{request.Id}'");
            }

            supplier.Type = request.Type;
            supplier.Status = request.Status;
            supplier.Name = request.Name;
            supplier.PrimaryContactId = request.PrimaryContactId;
            supplier.AlternateContactId = request.AlternateContactId;
            supplier.PrimarytContact = CreateOrUpdateContact(supplier.PrimarytContact, request.PrimarytContact);
            supplier.AlternateContact = CreateOrUpdateContact(supplier.AlternateContact, request.AlternateContact);
        }

        [IntentManaged(Mode.Fully)]
        private static Contact? CreateOrUpdateContact(Contact? entity, UpdateSupplierCommandAlternateContactDto dto)
        {
            if (dto == null)
            {
                return null;
            }
            entity ??= new Contact();
            entity.Id = dto.Id;
            entity.Type = dto.Type;
            entity.Status = dto.Status;
            entity.Title = dto?.Title;
            entity.Role = dto?.Role;
            entity.FirstName = dto.FirstName;
            entity.LastName = dto.LastName;
            entity.DisplayName = dto?.DisplayName;
            return entity;
        }
    }
}