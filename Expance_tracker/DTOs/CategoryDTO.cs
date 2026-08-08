namespace Expance_tracker.DTOs
{
    public class CategoryDTO
    {
        public int CategoryId { get; set; }
        public int UserId { get; set; }
        public string CategoryName { get; set; }
        public string Type { get; set; }
    }

    public class AddCategory
    {
        public int UserId { get; set; }
        public string CategoryName { get; set; }
        public string Type { get; set; }
    }

    public class GetCategoryWiseDataResquest
    {
        public int UserId { get; set; }
        public string TransactionType { get; set; }
    }
    public class GetCategoryWiseDataResponse
    {
        public string Category { get; set; }
        public int Total { get; set; }
    }
}
