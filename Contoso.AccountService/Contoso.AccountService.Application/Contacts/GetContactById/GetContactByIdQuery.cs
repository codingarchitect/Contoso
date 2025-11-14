using Contoso.AccountService.Application.Common.Interfaces;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.QueryModels", Version = "1.0")]

namespace Contoso.AccountService.Application.Contacts.GetContactById
{
    public class GetContactByIdQuery : IRequest<ContactDto>, IQuery
    {
        public GetContactByIdQuery(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; set; }
    }
}