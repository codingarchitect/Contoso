using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.Dtos.DtoModel", Version = "1.0")]

namespace Contoso.AccountService.Application.Customers
{
    public class CustomerDto
    {
        public CustomerDto()
        {
            Type = null!;
            Status = null!;
        }

        public Guid Id { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public string? Name { get; set; }
        public Guid? PrimaryContactId { get; set; }
        public Guid? AlternateContactId { get; set; }

        public static CustomerDto Create(
            Guid id,
            string type,
            string status,
            string? name,
            Guid? primaryContactId,
            Guid? alternateContactId)
        {
            return new CustomerDto
            {
                Id = id,
                Type = type,
                Status = status,
                Name = name,
                PrimaryContactId = primaryContactId,
                AlternateContactId = alternateContactId
            };
        }
    }
}