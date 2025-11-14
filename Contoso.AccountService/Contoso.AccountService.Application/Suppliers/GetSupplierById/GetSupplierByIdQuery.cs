using Contoso.AccountService.Application.Common.Interfaces;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.QueryModels", Version = "1.0")]

namespace Contoso.AccountService.Application.Suppliers.GetSupplierById
{
    public class GetSupplierByIdQuery : IRequest<SupplierDto>, IQuery
    {
        public GetSupplierByIdQuery(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; set; }
    }
}