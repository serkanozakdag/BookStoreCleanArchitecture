namespace BookStore.Domain.Entities
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }

        //ref: Collection Navigation property
        public ICollection<Book> Books { get; set; }
    }
}
