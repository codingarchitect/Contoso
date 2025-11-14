using AutoMapper;
using Contoso.AccountService.Domain.Common.Exceptions;
using Contoso.AccountService.Domain.Repositories;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.QueryHandler", Version = "1.0")]

namespace Contoso.AccountService.Application.Suppliers.GetSupplierById
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public class GetSupplierByIdQueryHandler : IRequestHandler<GetSupplierByIdQuery, SupplierDto>
    {
        private readonly ISupplierRepository _supplierRepository;
        private readonly IMapper _mapper;

        [IntentManaged(Mode.Merge)]
        public GetSupplierByIdQueryHandler(ISupplierRepository supplierRepository, IMapper mapper)
        {
            _supplierRepository = supplierRepository;
            _mapper = mapper;
        }

        [IntentManaged(Mode.Fully, Body = Mode.Fully)]
        public async Task<SupplierDto> Handle(GetSupplierByIdQuery request, CancellationToken cancellationToken)
        {
            var supplier = await _supplierRepository.FindByIdAsync(request.Id, cancellationToken);
            if (supplier is null)
            {
                throw new NotFoundException($"Could not find Supplier '{request.Id}'");
            }
            return supplier.MapToSupplierDto(_mapper);
        }
    }
}