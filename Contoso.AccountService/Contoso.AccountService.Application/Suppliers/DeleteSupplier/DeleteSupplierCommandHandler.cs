using Contoso.AccountService.Domain.Common.Exceptions;
using Contoso.AccountService.Domain.Repositories;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.CommandHandler", Version = "2.0")]

namespace Contoso.AccountService.Application.Suppliers.DeleteSupplier
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public class DeleteSupplierCommandHandler : IRequestHandler<DeleteSupplierCommand>
    {
        private readonly ISupplierRepository _supplierRepository;

        [IntentManaged(Mode.Merge)]
        public DeleteSupplierCommandHandler(ISupplierRepository supplierRepository)
        {
            _supplierRepository = supplierRepository;
        }

        [IntentManaged(Mode.Fully, Body = Mode.Fully)]
        public async Task Handle(DeleteSupplierCommand request, CancellationToken cancellationToken)
        {
            var supplier = await _supplierRepository.FindByIdAsync(request.Id, cancellationToken);
            if (supplier is null)
            {
                throw new NotFoundException($"Could not find Supplier '{request.Id}'");
            }


            _supplierRepository.Remove(supplier);
        }
    }
}