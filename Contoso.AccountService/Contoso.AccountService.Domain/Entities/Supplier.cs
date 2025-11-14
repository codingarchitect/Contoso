using Intent.RoslynWeaver.Attributes;

[assembly: IntentTemplate("Intent.Entities.DomainEntity", Version = "2.0")]

namespace Contoso.AccountService.Domain.Entities
{
    public class Supplier
    {
        public Supplier()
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

        public virtual Contact? PrimarytContact { get; set; }

        public virtual Contact? AlternateContact { get; set; }
    }
}