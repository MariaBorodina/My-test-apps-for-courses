using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebApp1.Models;

namespace WebApp1.ViewModels
{
    public class TaleListViewModel
    {
        public IEnumerable<Tale> Tales { get; set; }
        public Category CurrentCategory { get; set; }
    }
}
