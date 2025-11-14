using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.Dtos.DtoModel", Version = "1.0")]

namespace Contoso.AccountService.Application.Suppliers
{
    public class SupplierDto
    {
        public SupplierDto()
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

        public static SupplierDto Create(
            Guid id,
            string type,
            string status,
            string? name,
            Guid? primaryContactId,
            Guid? alternateContactId)
        {
            return new SupplierDto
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