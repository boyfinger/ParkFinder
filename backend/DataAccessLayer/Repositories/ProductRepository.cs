using Core.Entities;
using Core.Interfaces.Repositories;


namespace DataAccessLayer.Repositories
{
    public class ProductRepository(ParkFinderMasterContext context) : GeneralRepository<Product>(context), IProductRepository;
}
