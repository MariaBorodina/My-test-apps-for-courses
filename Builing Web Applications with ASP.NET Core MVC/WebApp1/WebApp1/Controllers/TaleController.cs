using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebApp1.Models;

namespace WebApp1.Controllers
{
    public class TaleController : Controller
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly ITaleRepository _taleRepository;

        public TaleController(ITaleRepository taleRepository, ICategoryRepository categoryRepository)
        {
            _taleRepository = taleRepository;
            _categoryRepository = categoryRepository;
        }

        public ViewResult List()
        {
            ViewBag.Title = "Lots of tales";
            ViewBag.CurrentCategory = _categoryRepository.GetCategory(1);
            return View(_taleRepository.GetAllTales());
        }

        public IActionResult Details(int id)
        {
            var tale = _taleRepository.GetTale(id);
            if (tale == null)
                return NotFound();

            return View(tale);
        }
    }
}
