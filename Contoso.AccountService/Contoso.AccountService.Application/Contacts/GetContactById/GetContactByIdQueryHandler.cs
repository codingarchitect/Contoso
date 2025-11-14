using AutoMapper;
using Contoso.AccountService.Domain.Common.Exceptions;
using Contoso.AccountService.Domain.Repositories;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.QueryHandler", Version = "1.0")]

namespace Contoso.AccountService.Application.Contacts.GetContactById
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public class GetContactByIdQueryHandler : IRequestHandler<GetContactByIdQuery, ContactDto>
    {
        private readonly IContactRepository _contactRepository;
        private readonly IMapper _mapper;

        [IntentManaged(Mode.Merge)]
        public GetContactByIdQueryHandler(IContactRepository contactRepository, IMapper mapper)
        {
            _contactRepository = contactRepository;
            _mapper = mapper;
        }

        [IntentManaged(Mode.Fully, Body = Mode.Fully)]
        public async Task<ContactDto> Handle(GetContactByIdQuery request, CancellationToken cancellationToken)
        {
            var contact = await _contactRepository.FindByIdAsync(request.Id, cancellationToken);
            if (contact is null)
            {
                throw new NotFoundException($"Could not find Contact '{request.Id}'");
            }
            return contact.MapToContactDto(_mapper);
        }
    }
}