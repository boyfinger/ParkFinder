using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace DataAccessLayer.SeedDataConfigurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Category");
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Description).HasMaxLength(250);
            builder.Property(c => c.ParentId).IsRequired();

            builder.HasData(
                new Category {Id = 1, Name = "Women", Description = "Clothes for women", ParentId = 0 }, // 1
                new Category {Id = 2, Name = "Men", Description = "Clothes for man", ParentId = 0 }, // 2
                new Category {Id = 3, Name = "Kids", Description = "Clothes for kids", ParentId = 0 }, // 3
                new Category {Id = 4, Name = "Home", Description = "Home accessories", ParentId = 0 }, // 4
                new Category {Id = 5, Name = "Beauty", Description = "Beauty cosmetic", ParentId = 0 }, // 5

                new Category {Id = 6, Name = "Clothing", Description = "Clothing for women", ParentId = 1 }, // 6

                new Category {Id = 7, Name = "Clothing", Description = "Clothing for Men", ParentId = 2 }, // 7
                new Category {Id = 8, Name = "Accessories", Description = "Accessories for Men", ParentId = 2 }, // 8
                new Category {Id = 9, Name = "Shoes", Description = "Shoes for Men", ParentId = 2 }, // 9

                new Category {Id = 10, Name = "Clothing", Description = "Clothing for kids", ParentId = 3 }, // 10
                new Category {Id = 11, Name = "Outerwear", Description = "Outerwear for kids", ParentId = 3 }, // 11
                new Category {Id = 12, Name = "Accessories", Description = "Accessories for kids", ParentId = 3 }, // 12

                new Category {Id = 13, Name = "Decorations", Description = "Home decorations", ParentId = 4 }, // 13

                new Category {Id = 14, Name = "Makeup", Description = "Makeup", ParentId = 5 }, // 14

                new Category {Id = 15, Name = "Cardigan & sweaters", Description = "Cardigan & sweater", ParentId = 6 }, // 15
                new Category {Id = 16, Name = "Top & T-Shirt", Description = "Top & T-Shirt", ParentId = 6 }, // 16
                new Category {Id = 17, Name = "Dresses", Description = "Dresses", ParentId = 6 }, // 17

                new Category {Id = 18, Name = "Hoodies & sweatshirts", Description = "Hoodies & sweatshirts for men", ParentId = 7 }, // 18
                new Category {Id = 19, Name = "Pants", Description = "Pants for men", ParentId = 7 }, // 19
                new Category {Id = 20, Name = "Shirts", Description = "Shirts for men", ParentId = 8 }, // 20
                new Category {Id = 21, Name = "Jewelry", Description = "Jewelry for men", ParentId = 8 }, // 21
                new Category {Id = 22, Name = "Hats and Caps", Description = "Hats and Caps for men", ParentId = 8 }, // 22

                new Category {Id = 23, Name = "Sweaters & Sweatshirts", Description = "Sweaters & Sweatshirts for kids", ParentId = 10 }, // 23
                new Category {Id = 24, Name = "Pants & leggings", Description = "Pants & leggings for kids", ParentId = 10 }, // 24
                new Category {Id = 25, Name = "Top & T-Shirt", Description = "Top & T-Shirt", ParentId = 10 } // 25

                );
        }
    }
}
