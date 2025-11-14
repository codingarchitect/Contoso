using Intent.RoslynWeaver.Attributes;

[assembly: IntentTemplate("Intent.Entities.DomainEntity", Version = "2.0")]

namespace Contoso.AccountService.Domain.Entities
{
    public class Contact
    {
        public Contact()
        {
            Type = null!;
            Status = null!;
            FirstName = null!;
            LastName = null!;
        }

        public Guid Id { get; set; }

        public string Type { get; set; }

        public string Status { get; set; }

        public string? Title { get; set; }

        public string? Role { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string? DisplayName { get; set; }
    }
}