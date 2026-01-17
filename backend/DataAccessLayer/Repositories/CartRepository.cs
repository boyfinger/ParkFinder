using Core.Entities;
using Core.Interfaces.Repositories;


namespace DataAccessLayer.Repositories
{
    public class CartRepository(ParkFinderMasterContext context) : GeneralRepository<Cart>(context), ICartRepository;
}
