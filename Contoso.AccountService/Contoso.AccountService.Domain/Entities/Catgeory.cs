using Intent.RoslynWeaver.Attributes;

[assembly: IntentTemplate("Intent.Entities.DomainEntity", Version = "2.0")]

namespace Contoso.AccountService.Domain.Entities
{
    public class Catgeory
    {
        public Catgeory()
        {
            Name = null!;
        }

        public Guid Id { get; set; }

        public string Name { get; set; }

        public Guid? ParentCategoryId { get; set; }

        public virtual Catgeory? ParentCategory { get; set; }
    }
}