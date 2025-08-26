using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tarker.Booking.Domain.Entities.Customer;

namespace Tarker.Booking.Persistence.Configuration
{
    public class CustomerConfiguration
    {
        public CustomerConfiguration(EntityTypeBuilder<CustomerEntity> entityTypeBuilder)
        {
            entityTypeBuilder.HasKey(c => c.CustomerId);
            entityTypeBuilder.Property(c => c.FullName).IsRequired();
            entityTypeBuilder.Property(c => c.DocumentNumber).IsRequired();
            entityTypeBuilder.HasMany(c => c.Bookings)
                .WithOne(c => c.Customer)
                .HasForeignKey(c => c.CustomerId);
        }
    }
}
