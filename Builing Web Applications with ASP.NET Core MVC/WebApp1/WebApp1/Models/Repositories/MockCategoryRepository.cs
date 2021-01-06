using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApp1.Models
{
    public class MockCategoryRepository : ICategoryRepository
    {
        private List<Category> _categories = new List<Category>()
            {
                new Category{ Id = 1, Name = "Sleeping", Description = "Slow and calming"},
                new Category{ Id = 2, Name = "Eating", Description = "About food"},
                new Category{ Id = 3, Name = "Entertaining", Description = "With game design"},
            };


        public IEnumerable<Category> GetAllCtagories()
        {
            return _categories;
        }

        public Category GetCategory(int id)
        {
            return _categories.FirstOrDefault(c => c.Id == id);
        }
    }
}
