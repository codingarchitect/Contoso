using Contoso.AccountService.Domain.Common.Exceptions;
using Contoso.AccountService.Domain.Entities;
using Contoso.AccountService.Domain.Repositories;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.CommandHandler", Version = "2.0")]

namespace Contoso.AccountService.Application.Customers.UpdateCustomer
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand>
    {
        private readonly ICustomerRepository _customerRepository;

        [IntentManaged(Mode.Merge)]
        public UpdateCustomerCommandHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        [IntentManaged(Mode.Fully, Body = Mode.Fully)]
        public async Task Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
        {
            var customer = await _customerRepository.FindByIdAsync(request.Id, cancellationToken);
            if (customer is null)
            {
                throw new NotFoundException($"Could not find Customer '{request.Id}'");
            }

            customer.Type = request.Type;
            customer.Status = request.Status;
            customer.Name = request.Name;
            customer.PrimaryContactId = request.PrimaryContactId;
            customer.AlternateContactId = request.AlternateContactId;
            customer.PrimaryContact = CreateOrUpdateContact(customer.PrimaryContact, request.PrimaryContact);
            customer.AlternateContact = CreateOrUpdateContact(customer.AlternateContact, request.AlternateContact);
        }

        [IntentManaged(Mode.Fully)]
        private static Contact? CreateOrUpdateContact(Contact? entity, UpdateCustomerCommandAlternateContactDto dto)
        {
            if (dto == null)
            {
                return null;
            }
            entity ??= new Contact();
            entity.Id = dto.Id;
            entity.Type = dto.Type;
            entity.Status = dto.Status;
            entity.Title = dto?.Title;
            entity.Role = dto?.Role;
            entity.FirstName = dto.FirstName;
            entity.LastName = dto.LastName;
            entity.DisplayName = dto?.DisplayName;
            return entity;
        }
    }
}