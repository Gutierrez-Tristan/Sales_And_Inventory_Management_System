namespace SAIMS.Model
{
    public class CategoryModel
    {
        public int CategoryID { get; set; }
        public string Name { get; set; } = "";
        public int ProductCount { get; set; }   // how many products use this category
    }
}