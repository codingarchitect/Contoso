using Contoso.AccountService.Domain.Entities;
using Contoso.AccountService.Domain.Repositories;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.CommandHandler", Version = "2.0")]

namespace Contoso.AccountService.Application.Customers.CreateCustomer
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, Guid>
    {
        private readonly ICustomerRepository _customerRepository;

        [IntentManaged(Mode.Merge)]
        public CreateCustomerCommandHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        [IntentManaged(Mode.Fully, Body = Mode.Fully)]
        public async Task<Guid> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
        {
            var customer = new Customer
            {
                Type = request.Type,
                Status = request.Status,
                Name = request.Name,
                PrimaryContact = request.PrimaryContact is not null
                    ? new Contact
                    {
                        Type = request.PrimaryContact.Type,
                        Status = request.PrimaryContact.Status,
                        Title = request.PrimaryContact?.Title,
                        Role = request.PrimaryContact?.Role,
                        FirstName = request.PrimaryContact.FirstName,
                        LastName = request.PrimaryContact.LastName,
                        DisplayName = request.PrimaryContact?.DisplayName
                    }
                    : null,
                AlternateContact = request.AlternateContact is not null
                    ? new Contact
                    {
                        Type = request.AlternateContact.Type,
                        Status = request.AlternateContact.Status,
                        Title = request.AlternateContact?.Title,
                        Role = request.AlternateContact?.Role,
                        FirstName = request.AlternateContact.FirstName,
                        LastName = request.AlternateContact.LastName,
                        DisplayName = request.AlternateContact?.DisplayName
                    }
                    : null
            };

            _customerRepository.Add(customer);
            await _customerRepository.UnitOfWork.SaveChangesAsync(cancellationToken);
            return customer.Id;
        }
    }
}