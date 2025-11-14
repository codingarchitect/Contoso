using Contoso.AccountService.Domain.Common.Exceptions;
using Contoso.AccountService.Domain.Repositories;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.CommandHandler", Version = "2.0")]

namespace Contoso.AccountService.Application.Contacts.DeleteContact
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public class DeleteContactCommandHandler : IRequestHandler<DeleteContactCommand>
    {
        private readonly IContactRepository _contactRepository;

        [IntentManaged(Mode.Merge)]
        public DeleteContactCommandHandler(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }

        [IntentManaged(Mode.Fully, Body = Mode.Fully)]
        public async Task Handle(DeleteContactCommand request, CancellationToken cancellationToken)
        {
            var contact = await _contactRepository.FindByIdAsync(request.Id, cancellationToken);
            if (contact is null)
            {
                throw new NotFoundException($"Could not find Contact '{request.Id}'");
            }


            _contactRepository.Remove(contact);
        }
    }
}