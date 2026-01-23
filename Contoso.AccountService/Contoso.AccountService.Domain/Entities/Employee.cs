using Intent.RoslynWeaver.Attributes;

[assembly: IntentTemplate("Intent.Entities.DomainEntity", Version = "2.0")]

namespace Contoso.AccountService.Domain.Entities
{
    public class Employee
    {
        public Employee()
        {
            Name = null!;
        }

        public Guid Id { get; set; }

        public string Name { get; set; }

        public Guid? ManagerId { get; set; }

        public virtual Employee? Manager { get; set; }
    }
}