namespace BookStore.Presentation.LinkModels
{
    public class RootResponse
    {
        public string Name { get; set; } = "Bookstore API";
        public string Version { get; set; } = "v1";


        public List<Link> Links { get; set; }

        public RootResponse()
        {
            Links = new List<Link>();
        }
    }
}
