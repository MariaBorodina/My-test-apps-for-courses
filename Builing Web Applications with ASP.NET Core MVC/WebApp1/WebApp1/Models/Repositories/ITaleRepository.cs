using System.Collections.Generic;

namespace WebApp1.Models
{
    public interface ITaleRepository
    {
        IEnumerable<Tale> GetAllTales();
        Tale GetTale(int id);
    }
}
