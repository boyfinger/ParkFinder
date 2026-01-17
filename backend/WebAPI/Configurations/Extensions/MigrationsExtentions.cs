

namespace Presentation.Configurations.Extensions
{
    public static class MigrationsExtentions
    {
        public static void ApplyMigrations(this IApplicationBuilder app)
        {
            //using IServiceScope scope = app.ApplicationServices.CreateScope();

            //using HmwebsiteContext context = scope.ServiceProvider.GetRequiredService<HmwebsiteContext>();
            //if (!context.Database.CanConnect())
            //context.Database.Migrate();
        }
        //use when needed
        public static void SeedMasterDataFromSqlFile(this IApplicationBuilder app)
        {
            //using IServiceScope scope = app.ApplicationServices.CreateScope();
            //using HmwebsiteContext context = scope.ServiceProvider.GetRequiredService<HmwebsiteContext>();


            //if (!context.Categories.Any() && !context.Sizes.Any() && !context.Products.Any() && !context.ProductPricings.Any())
            //{

            //    var sqlFilePath = Path.Combine(Directory.GetCurrentDirectory(), "SeedData", "MasterDataSeed.sql");
            //    var sqlScript = File.ReadAllText(sqlFilePath);
            //    context.Database.ExecuteSqlRaw(sqlScript);
            //}
        }
    }
}
