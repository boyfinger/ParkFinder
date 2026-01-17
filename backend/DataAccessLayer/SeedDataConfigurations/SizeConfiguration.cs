using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace DataAccessLayer.SeedDataConfigurations
{
    public class SizeConfiguration : IEntityTypeConfiguration<Size>
    {
        public void Configure(EntityTypeBuilder<Size> builder)
        {
            builder.ToTable("size");
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Name).IsRequired().HasMaxLength(10);
            builder.Property(s => s.Quantity).IsRequired();

           
            builder.HasData(
                new Size { Id = 1, Name = "S", Quantity = 10 }
          
            );
        }
    }
}
