using Contoso.AccountService.Application.Common.Interfaces;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.QueryModels", Version = "1.0")]

namespace Contoso.AccountService.Application.Suppliers.GetSuppliers
{
    public class GetSuppliersQuery : IRequest<List<SupplierDto>>, IQuery
    {
        public GetSuppliersQuery()
        {
        }
    }
}