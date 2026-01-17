using Core.Entities;
using Core.Interfaces.Repositories;


namespace DataAccessLayer.Repositories
{
    public class CategoryRepository(ParkFinderMasterContext context)
        : GeneralRepository<Category>(context), ICategoryRepository;
}
