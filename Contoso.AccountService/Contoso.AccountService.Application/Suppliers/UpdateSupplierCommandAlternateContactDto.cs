using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.Dtos.DtoModel", Version = "1.0")]

namespace Contoso.AccountService.Application.Suppliers
{
    public class UpdateSupplierCommandAlternateContactDto
    {
        public UpdateSupplierCommandAlternateContactDto()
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

        public static UpdateSupplierCommandAlternateContactDto Create(
            Guid id,
            string type,
            string status,
            string? title,
            string? role,
            string firstName,
            string lastName,
            string? displayName)
        {
            return new UpdateSupplierCommandAlternateContactDto
            {
                Id = id,
                Type = type,
                Status = status,
                Title = title,
                Role = role,
                FirstName = firstName,
                LastName = lastName,
                DisplayName = displayName
            };
        }
    }
}