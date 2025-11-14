using Contoso.AccountService.Application.Common.Interfaces;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.CommandModels", Version = "1.0")]

namespace Contoso.AccountService.Application.Suppliers.DeleteSupplier
{
    public class DeleteSupplierCommand : IRequest, ICommand
    {
        public DeleteSupplierCommand(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; set; }
    }
}