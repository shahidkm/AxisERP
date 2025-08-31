namespace AxisERP.Models
{

    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public string EntryBy { get; set; }
        public DateTime CreatedDate { get; set; }= DateTime.Now;
        //public int? ParentCategoryId { get; set; } // For nested categories

        public ICollection<Product> Products { get; set; }
    }
}
