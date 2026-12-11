using Market.Domain.Entities.Sales;

namespace Market.Infrastructure.Database.Configurations.Sales;

public class OrderConfiguration : IEntityTypeConfiguration<OrderEntity>
{
    public void Configure(EntityTypeBuilder<OrderEntity> builder)
    {
        builder
            .ToTable("Orders");

        builder
            .Property(x => x.ReferenceNumber)
            .IsRequired()
            .HasMaxLength(OrderEntity.Constraints.ReferenceNumberMaxLength);

        builder
            .Property(x => x.Note)
            .HasMaxLength(OrderEntity.Constraints.NoteMaxLength);

        builder
            .Property(x => x.TotalAmount)
            .IsRequired()
            .HasPrecision(OrderEntity.Constraints.AmountPrecision, OrderEntity.Constraints.AmountScale);

        builder
            .Property(x => x.OpenedAtUtc)
            .IsRequired();

        builder
            .Property(x => x.Status)
            .IsRequired();

        builder
            .HasIndex(x => x.TableId)
            .IsUnique()
            .HasFilter("[Status] = 1 AND [IsDeleted] = 0");

        builder
            .HasOne(x => x.Table)
            .WithMany()
            .HasForeignKey(x => x.TableId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Shift)
            .WithMany()
            .HasForeignKey(x => x.ShiftId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.WaiterUser)
            .WithMany()
            .HasForeignKey(x => x.WaiterUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
