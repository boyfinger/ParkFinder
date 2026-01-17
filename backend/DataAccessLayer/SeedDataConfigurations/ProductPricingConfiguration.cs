using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Globalization;


namespace DataAccessLayer.SeedDataConfigurations
{
    public class ProductPricingConfiguration : IEntityTypeConfiguration<ProductPricing>
    {
        public void Configure(EntityTypeBuilder<ProductPricing> builder)
        {
            builder.ToTable("ProductPricing");
            builder.HasKey(pp => pp.PricingId);
            builder.Property(pp => pp.Price).IsRequired().HasColumnType("decimal(18,2)");

            builder.HasData(
                  new ProductPricing { PricingId = 1, ProductId = 1, Price = 29.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 2, ProductId = 1, Price = 24.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },


                    new ProductPricing { PricingId = 3, ProductId = 2, Price = 35.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 4, ProductId = 2, Price = 30.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

               
                    new ProductPricing { PricingId = 5, ProductId = 3, Price = 35.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 6, ProductId = 3, Price = 30.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

                   
                    new ProductPricing { PricingId = 7, ProductId = 4, Price = 45.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 8, ProductId = 4, Price = 39.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

                  
                    new ProductPricing { PricingId = 9, ProductId = 5, Price = 22.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 10, ProductId = 5, Price = 19.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

       
                    new ProductPricing { PricingId = 11, ProductId = 6, Price = 18.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 12, ProductId = 6, Price = 15.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

              
                    new ProductPricing { PricingId = 13, ProductId = 7, Price = 19.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 14, ProductId = 7, Price = 16.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

              
                    new ProductPricing { PricingId = 15, ProductId = 8, Price = 20.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 16, ProductId = 8, Price = 17.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

            
                    new ProductPricing { PricingId = 17, ProductId = 9, Price = 59.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 18, ProductId = 9, Price = 49.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

                   
                    new ProductPricing { PricingId = 19, ProductId = 10, Price = 69.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 20, ProductId = 10, Price = 59.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

            
                    new ProductPricing { PricingId = 21, ProductId = 11, Price = 29.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 22, ProductId = 11, Price = 24.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

                    new ProductPricing { PricingId = 23, ProductId = 12, Price = 55.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 24, ProductId = 12, Price = 45.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

                
                    new ProductPricing { PricingId = 25, ProductId = 13, Price = 32.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 26, ProductId = 13, Price = 27.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

                 
                    new ProductPricing { PricingId = 27, ProductId = 14, Price = 34.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 28, ProductId = 14, Price = 28.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

                   
                    new ProductPricing { PricingId = 29, ProductId = 15, Price = 25.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 30, ProductId = 15, Price = 21.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

                    
                    new ProductPricing { PricingId = 31, ProductId = 16, Price = 28.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 32, ProductId = 16, Price = 23.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

                   
                    new ProductPricing { PricingId = 33, ProductId = 17, Price = 30.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 34, ProductId = 17, Price = 26.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

                   
                    new ProductPricing { PricingId = 35, ProductId = 18, Price = 39.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 36, ProductId = 18, Price = 34.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

                    
                    new ProductPricing { PricingId = 37, ProductId = 19, Price = 27.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 38, ProductId = 19, Price = 22.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

                   
                    new ProductPricing { PricingId = 39, ProductId = 20, Price = 45.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 40, ProductId = 20, Price = 39.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

                   
                    new ProductPricing { PricingId = 41, ProductId = 21, Price = 70.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 42, ProductId = 21, Price = 62.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

                    
                    new ProductPricing { PricingId = 43, ProductId = 22, Price = 49.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 44, ProductId = 22, Price = 42.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

                   
                    new ProductPricing { PricingId = 45, ProductId = 23, Price = 39.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 46, ProductId = 23, Price = 34.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

           
                    new ProductPricing { PricingId = 47, ProductId = 24, Price = 31.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 48, ProductId = 24, Price = 27.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

                   
                    new ProductPricing { PricingId = 49, ProductId = 25, Price = 52.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 50, ProductId = 25, Price = 45.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },


                    new ProductPricing { PricingId = 51, ProductId = 26, Price = 33.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 52, ProductId = 26, Price = 29.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },


                    new ProductPricing { PricingId = 53, ProductId = 27, Price = 26.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 54, ProductId = 27, Price = 22.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },


                    new ProductPricing { PricingId = 55, ProductId = 28, Price = 18.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 56, ProductId = 28, Price = 15.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },


                    new ProductPricing { PricingId = 57, ProductId = 29, Price = 16.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 58, ProductId = 29, Price = 13.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },


                    new ProductPricing { PricingId = 59, ProductId = 30, Price = 49.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 60, ProductId = 30, Price = 42.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },


                    new ProductPricing { PricingId = 61, ProductId = 31, Price = 29.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 62, ProductId = 31, Price = 25.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },


                    new ProductPricing { PricingId = 63, ProductId = 32, Price = 34.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 64, ProductId = 32, Price = 29.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },


                    new ProductPricing { PricingId = 65, ProductId = 33, Price = 19.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 66, ProductId = 33, Price = 16.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

                    new ProductPricing { PricingId = 67, ProductId = 34, Price = 24.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 68, ProductId = 34, Price = 20.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

  
                    new ProductPricing { PricingId = 69, ProductId = 35, Price = 39.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 70, ProductId = 35, Price = 34.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) },

    
                    new ProductPricing { PricingId = 71, ProductId = 36, Price = 19.99, PricingType = "Standard", StartDate = null, EndDate = null },
                    new ProductPricing { PricingId = 72, ProductId = 36, Price = 16.99, PricingType = "Sale", StartDate = DateOnly.Parse("2024-11-01", CultureInfo.InvariantCulture), EndDate = DateOnly.Parse("2024-12-31", CultureInfo.InvariantCulture) }


            );
        }
    }
}
