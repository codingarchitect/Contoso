using Contoso.AccountService.Domain.Entities;
using Contoso.AccountService.Domain.Repositories;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.CommandHandler", Version = "2.0")]

namespace Contoso.AccountService.Application.Contacts.CreateContact
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public class CreateContactCommandHandler : IRequestHandler<CreateContactCommand, Guid>
    {
        private readonly IContactRepository _contactRepository;

        [IntentManaged(Mode.Merge)]
        public CreateContactCommandHandler(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }

        [IntentManaged(Mode.Fully, Body = Mode.Fully)]
        public async Task<Guid> Handle(CreateContactCommand request, CancellationToken cancellationToken)
        {
            var contact = new Contact
            {
                Type = request.Type,
                Status = request.Status,
                Title = request.Title,
                Role = request.Role,
                FirstName = request.FirstName,
                LastName = request.LastName,
                DisplayName = request.DisplayName
            };

            _contactRepository.Add(contact);
            await _contactRepository.UnitOfWork.SaveChangesAsync(cancellationToken);
            return contact.Id;
        }
    }
}