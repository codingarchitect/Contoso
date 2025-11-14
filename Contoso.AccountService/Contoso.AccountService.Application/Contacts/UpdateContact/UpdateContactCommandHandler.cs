using Contoso.AccountService.Domain.Common.Exceptions;
using Contoso.AccountService.Domain.Repositories;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.CommandHandler", Version = "2.0")]

namespace Contoso.AccountService.Application.Contacts.UpdateContact
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public class UpdateContactCommandHandler : IRequestHandler<UpdateContactCommand>
    {
        private readonly IContactRepository _contactRepository;

        [IntentManaged(Mode.Merge)]
        public UpdateContactCommandHandler(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }

        [IntentManaged(Mode.Fully, Body = Mode.Fully)]
        public async Task Handle(UpdateContactCommand request, CancellationToken cancellationToken)
        {
            var contact = await _contactRepository.FindByIdAsync(request.Id, cancellationToken);
            if (contact is null)
            {
                throw new NotFoundException($"Could not find Contact '{request.Id}'");
            }

            contact.Type = request.Type;
            contact.Status = request.Status;
            contact.Title = request.Title;
            contact.Role = request.Role;
            contact.FirstName = request.FirstName;
            contact.LastName = request.LastName;
            contact.DisplayName = request.DisplayName;
        }
    }
}