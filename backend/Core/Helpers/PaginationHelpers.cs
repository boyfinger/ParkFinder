using Core.Entities;


namespace Core.Helpers
{
    public static class PaginationHelpers
    {
        public static PaginatedList<T> PaginateResult<T>(IQueryable<T> result, int? pageIndex, int? pageSize)
        {
            return PaginatedList<T>.ToPagedList(result, pageIndex, pageSize);
        }
    }
}
