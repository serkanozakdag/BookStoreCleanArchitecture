using BookStore.Presentation.Models;

namespace BookStore.Presentation.LinkModels
{
    public class LinkResponse
    {
        public bool HasLinks { get; set; }
        public IEnumerable<Entity> ShapedEntities { get; set; }

        public LinkCollectionWrapper<Entity> LinkedEntities { get; set; }

        public LinkResponse()
        {

            ShapedEntities = new List<Entity>();
            LinkedEntities = new LinkCollectionWrapper<Entity>();
            
        }
    }
}
