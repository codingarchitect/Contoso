using Contoso.AccountService.Domain.Entities;
using Intent.RoslynWeaver.Attributes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.EntityFrameworkCore.EntityTypeConfiguration", Version = "1.0")]

namespace Contoso.AccountService.Infrastructure.Persistence.Configurations
{
    public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
    {
        public void Configure(EntityTypeBuilder<Supplier> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Type)
                .IsRequired();

            builder.Property(x => x.Status)
                .IsRequired();

            builder.Property(x => x.Name);

            builder.Property(x => x.PrimaryContactId);

            builder.Property(x => x.AlternateContactId);

            builder.HasOne(x => x.PrimarytContact)
                .WithOne()
                .HasForeignKey<Supplier>(x => x.PrimaryContactId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.AlternateContact)
                .WithOne()
                .HasForeignKey<Supplier>(x => x.AlternateContactId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}