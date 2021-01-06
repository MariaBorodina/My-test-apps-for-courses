using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace WebApp1.Models
{
    public class TaleRepository : ITaleRepository
    {
        private AppDbContext _context;

        public TaleRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Tale> GetAllTales()
        {
            return _context.Tales.Include(t => t.Category).ToList();
        }

        public Tale GetTale(int id)
        {
            return _context.Tales.Include(t => t.Category).FirstOrDefault(t => t.Id == id);
        }
    }
}
