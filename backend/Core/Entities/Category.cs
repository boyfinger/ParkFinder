namespace Core.Entities
{
    public partial class Category
    {
 
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public int ParentId { get; set; }
    }
}