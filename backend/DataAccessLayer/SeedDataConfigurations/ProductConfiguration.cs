using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.SeedDataConfigurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("product");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
            builder.Property(p => p.Status).IsRequired();
            builder.Property(p => p.Quantity).IsRequired();

            builder.HasData(
                new Product { Id = 1, Name = "Knit Sweater", Status = 1, Description = "Knit Sweater", Quantity = 10, CateId = 15, SizeId = 1, Image = "https://image.hm.com/assets/hm/3c/74/3c74ff1b336c9edbd3df803934c0220a2c0db508.jpg?imwidth=1260" }, 
                new Product { Id = 2, Name = "Rib-Knit Cardigan", Status = 1, Description = "Rib-Knit Cardigan", Quantity = 10, CateId = 15, SizeId = 1, Image = "https://image.hm.com/assets/hm/a1/db/a1db70ad3090ca4ab04935c44b44418a3caec790.jpg?imwidth=1260" },
                new Product { Id = 3, Name = "Rib-Knit Cardigan", Status = 1, Description = "Rib-Knit Cardigan", Quantity = 10, CateId = 15, SizeId = 1, Image = "https://image.hm.com/assets/hm/ee/b1/eeb1d3d116d617388691d50825b0616a68eedeca.jpg?imwidth=1260" }, 
                new Product { Id = 4, Name = "Long Cardigan", Status = 1, Description = "Long Cardigan", Quantity = 10, CateId = 15, SizeId = 1, Image = "https://image.hm.com/assets/hm/9c/79/9c79dca8c8974e8af286039bb46a81d9b3aedb3b.jpg?imwidth=1260" },
                new Product { Id = 5, Name = "Bead-Embellished Top", Status = 1, Description = "Bead-Embellished Top", Quantity = 10, CateId = 16, SizeId = 1, Image = "https://image.hm.com/assets/hm/cf/33/cf339bba4c7a5d047eb07c62932423cf5e4c4181.jpg?imwidth=1260" }, 
                new Product { Id = 6, Name = "Long-sleeved Top", Status = 1, Description = "Long-sleeved Top", Quantity = 10, CateId = 16, SizeId = 1, Image = "https://image.hm.com/assets/hm/8e/1e/8e1eb7eb7abba1ab41c3932b8e215da98961b869.jpg?imwidth=1260" }, 
                new Product { Id = 7, Name = "Long-sleeved Jersey Top", Status = 1, Description = "Long-sleeved Jersey Top", Quantity = 10, CateId = 16, SizeId = 1, Image = "https://image.hm.com/assets/hm/2a/ae/2aae461d5e0fd81c36b9632d95e0cfc76f54ce6d.jpg?imwidth=1260" }, 
                new Product { Id = 8, Name = "Long-sleeved Microfiber Top", Status = 1, Description = "Long-sleeved Microfiber Top", Quantity = 10, CateId = 16, SizeId = 1, Image = "https://image.hm.com/assets/hm/d2/48/d248c1e4765a9721932873c1137953f2811226aa.jpg?imwidth=1260" }, 
                new Product { Id = 9, Name = "Single-Breasted Coat", Status = 1, Description = "Single-Breasted Coat", Quantity = 10, CateId = 17, SizeId = 1, Image = "https://image.hm.com/assets/hm/4d/4e/4d4e82b7996e45085fe4f1e20a5fa2b76b2a4890.jpg?imwidth=1536" }, 
                new Product { Id = 10, Name = "Handmade Wool-Blend Coat", Status = 1, Description = "Handmade Wool-Blend Coat", Quantity = 10, CateId = 17, SizeId = 1, Image = "https://image.hm.com/assets/hm/8f/a5/8fa5ddc61f40587a11f68c25941280261980c016.jpg?imwidth=1536" }, 
                new Product { Id = 11, Name = "Short-Sleeved Mohair-Blend Top", Status = 1, Description = "Short-Sleeved Mohair-Blend Top", Quantity = 10, CateId = 17, SizeId = 1, Image = "https://image.hm.com/assets/hm/70/e9/70e9b4fd6c6c6197bea73b241980b5e3ba332a9e.jpg?imwidth=1536" },
                new Product { Id = 12, Name = "Rib-Knit Mock Turtleneck Dress", Status = 1, Description = "Rib-Knit Mock Turtleneck Dress", Quantity = 10, CateId = 17, SizeId = 1, Image = "https://image.hm.com/assets/hm/86/1d/861d0d43f68fd21962ae9827acf4130990bb6600.jpg?imwidth=1536" }, 
                new Product { Id = 13, Name = "Over-sized Fit Printed Hoodie", Status = 1, Description = "Over-sized Fit Printed Hoodie", Quantity = 18, CateId = 18, SizeId = 1, Image = "https://image.hm.com/assets/hm/22/92/2292ed00f7425dabe5cc91cb7ad44c268f4edbee.jpg?imwidth=768" }, 
                new Product { Id = 14, Name = "Loose Fit Hoodie", Status = 1, Description = "Loose Fit Hoodie", Quantity = 18, CateId = 18, SizeId = 1, Image = "https://image.hm.com/assets/hm/71/75/71754d7694ad4e6b8140a9c4a6632bff24264468.jpg?imwidth=768" }, 
                new Product { Id = 15, Name = "Loose Fit Sports Hoodie in DryMove™", Status = 1, Description = "Loose Fit Sports Hoodie in DryMove™", Quantity = 18, CateId = 18, SizeId = 1, Image = "https://image.hm.com/assets/hm/c3/cd/c3cdb11ccce4c7222a806e8e2e1183181babe80b.jpg?imwidth=768" }, 
                new Product { Id = 16, Name = "Loose Fit Sweatshirt", Status = 1, Description = "Loose Fit Sweatshirt", Quantity = 18, CateId = 18, SizeId = 1, Image = "https://image.hm.com/assets/hm/52/bc/52bcadebd6bebe1d2c2228655f3f061be195d457.jpg?imwidth=768" }, 
                new Product { Id = 17, Name = "Regular Fit Ripstop Cargo Pants", Status = 1, Description = "Regular Fit Ripstop Cargo Pants", Quantity = 19, CateId = 19, SizeId = 1, Image = "https://image.hm.com/assets/hm/18/74/18746823ff2249afa0ce6f04c78d7512593d2cca.jpg?imwidth=768" }, 
                new Product { Id = 18, Name = "Skinny Fit Suit Pants", Status = 1, Description = "Skinny Fit Suit Pants", Quantity = 19, CateId = 19, SizeId = 1, Image = "https://image.hm.com/assets/hm/57/2b/572b405ceaae36c2d31b4ad520f740c8cd32abe6.jpg?imwidth=768" },
                new Product { Id = 19, Name = "Regular Fit Sports Cargo Joggers", Status = 1, Description = "Regular Fit Sports Cargo Joggers", Quantity = 19, CateId = 19, SizeId = 1, Image = "https://image.hm.com/assets/hm/29/4f/294f19dc81480e05ecee19b03f422f6717d6beb2.jpg?imwidth=768" }, 
                new Product { Id = 20, Name = "Sports Pants in DryMove™", Status = 1, Description = "Sports Pants in DryMove™", Quantity = 19, CateId = 19, SizeId = 1, Image = "https://image.hm.com/assets/hm/dc/8a/dc8a4c21a5a52f7bc4830191c63337a7080c932a.jpg?imwidth=768" },
                new Product { Id = 21, Name = "Relaxed Fit Twill Shirt", Status = 1, Description = "Relaxed Fit Twill Shirt", Quantity = 20, CateId = 20, SizeId = 1, Image = "https://image.hm.com/assets/hm/af/5b/af5bc2554eac0ea2a3649dc9b730751614636733.jpg?imwidth=768" },
                new Product { Id = 22, Name = "Over-shirt", Status = 1, Description = "Over-shirt", Quantity = 20, CateId = 20, SizeId = 1, Image = "https://image.hm.com/assets/hm/7e/dd/7eddd2915739c10b4ec1b19e940dc03075058283.jpg?imwidth=768" },
                new Product { Id = 23, Name = "Relaxed Fit Flannel Shirt", Status = 1, Description = "Relaxed Fit Flannel Shirt", Quantity = 20, CateId = 20, SizeId = 1, Image = "https://image.hm.com/assets/hm/5d/bf/5dbf08f521b8cdbdad7595ba1cf3a7af8e9a12a1.jpg?imwidth=768" },
                new Product { Id = 24, Name = "Relaxed Fit Twill Shirt", Status = 1, Description = "Relaxed Fit Twill Shirt", Quantity = 20, CateId = 20, SizeId = 1, Image = "https://image.hm.com/assets/hm/a6/32/a6324d7252375d40d41e678311193140f316d438.jpg?imwidth=768" },
                new Product { Id = 25, Name = "2-piece Cotton Set", Status = 1, Description = "2-piece Cotton Set", Quantity = 20, CateId = 23, SizeId = 1, Image = "https://image.hm.com/assets/hm/07/71/07711272fc542145502aadcf7050b22dee46f1b4.jpg?imwidth=768" },
                new Product { Id = 26, Name = "2-piece Sweatsuit", Status = 1, Description = "2-piece Sweatsuit", Quantity = 20, CateId = 23, SizeId = 1, Image = "https://image.hm.com/assets/hm/45/c2/45c2c41d5c2746db2179bfc1d0aa67039e8637bf.jpg?imwidth=768" },
                new Product { Id = 27, Name = "2-pack Cotton Sweatshirts", Status = 1, Description = "2-pack Cotton Sweatshirts", Quantity = 20, CateId = 23, SizeId = 1, Image = "https://image.hm.com/assets/hm/e2/a2/e2a2a065d7d4c73a363797c250378a5730d6eeb9.jpg?imwidth=768" },
                new Product { Id = 28, Name = "2-piece Cotton-Knit Set", Status = 1, Description = "2-piece Cotton-Knit Set", Quantity = 20, CateId = 23, SizeId = 1, Image = "https://image.hm.com/assets/hm/c0/1b/c01b16477bd2868326d24e0f861579dd24d46e3e.jpg?imwidth=768" },
                new Product { Id = 29, Name = "6-piece Bodysuit and Pants Set", Status = 1, Description = "6-piece Bodysuit and Pants Set", Quantity = 20, CateId = 24, SizeId = 1, Image = "https://image.hm.com/assets/hm/37/84/37843ff9ddbb823de7dc1db815490b6088b72871.jpg?imwidth=768" },
                new Product { Id = 30, Name = "3-pack Fold-over-Waist Leggings", Status = 1, Description = "3-pack Fold-over-Waist Leggings", Quantity = 20, CateId = 24, SizeId = 1, Image = "https://image.hm.com/assets/hm/9d/dc/9ddcfab8ff6af09d994f7c28beedd6b6e45a26b0.jpg?imwidth=768" },
                new Product { Id = 31, Name = "2-piece Cotton Set", Status = 1, Description = "2-piece Cotton Set", Quantity = 20, CateId = 24, SizeId = 1, Image = "https://image.hm.com/assets/hm/d4/e6/d4e6935bea2b85e3b16ab1128cbc9084ab621c01.jpg?imwidth=768" },
                new Product { Id = 32, Name = "2-piece Cotton Set", Status = 1, Description = "2-piece Cotton Set", Quantity = 20, CateId = 24, SizeId = 1, Image = "https://image.hm.com/assets/hm/07/71/07711272fc542145502aadcf7050b22dee46f1b4.jpg?imwidth=768" },
                new Product { Id = 33, Name = "Knit Cotton Bonnet", Status = 1, Description = "Knit Cotton Bonnet", Quantity = 20, CateId = 25, SizeId = 1, Image = "https://image.hm.com/assets/hm/3b/ea/3bea43d295cffc85e9e04e8b4d677f98c25e0c7a.jpg?imwidth=768" },
                new Product { Id = 34, Name = "Cotton Muslin Comfort Blanket", Status = 1, Description = "Cotton Muslin Comfort Blanket", Quantity = 20, CateId = 25, SizeId = 1, Image = "https://image.hm.com/assets/hm/6a/ff/6aff8e0f0101b58bf6c7db4bf0f616e983133c19.jpg?imwidth=768" },
                new Product { Id = 35, Name = "Wool-Knit Beanie", Status = 1, Description = "Wool-Knit Beanie", Quantity = 20, CateId = 25, SizeId = 1, Image = "https://image.hm.com/assets/hm/e4/9f/e49fd7117336c59de690e4a10c781fe6c1e28fda.jpg?imwidth=768" },
                new Product { Id = 36, Name = "Wool-Knit Beanie", Status = 1, Description = "Wool-Knit Beanie", Quantity = 20, CateId = 25, SizeId = 1, Image = "https://image.hm.com/assets/hm/08/53/08532fcf6fa0ad880f09553e6f42ab6e7e63257b.jpg?imwidth=768" }
                            );


        }
    }
}
