using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApp1.Models
{
    public class MockTaleRepository : ITaleRepository
    {
        private List<Tale> _tales;

        public MockTaleRepository()
        {
            var categRep = new MockCategoryRepository();

            _tales = new List<Tale>()
            {
                new Tale { Id = 1, Name = "Tale1", Price = 0.2M, ShortDescription = "tale 1 description", CategoryId = 1, Category = categRep.GetCategory(1), ImageThumbnailUrl="/Images/baby-alpaca-thumb.jpg"},
                new Tale { Id = 2, Name = "Tale2", Price = 1.3M, ShortDescription = "tale 2 description", CategoryId = 2, Category = categRep.GetCategory(2), ImageThumbnailUrl="/Images/chicken-thumb.jpg"},
                new Tale { Id = 3, Name = "Tale3", Price = 0.5M, ShortDescription = "tale 3 description", CategoryId = 2, Category = categRep.GetCategory(2), ImageThumbnailUrl="/Images/husky-puppy-thumb.jpg"},
                new Tale { Id = 4, Name = "Tale4", Price = 1.9M, ShortDescription = "tale 4 description", CategoryId = 3, Category = categRep.GetCategory(3), ImageThumbnailUrl="/Images/spitz-puppy-thumb.jpg"},
            };
        }

        public IEnumerable<Tale> GetAllTales()
        {
            return _tales;
        }

        public Tale GetTale(int id)
        {
            return _tales.FirstOrDefault(c => c.Id == id);
        }
    }
}
