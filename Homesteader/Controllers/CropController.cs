using Homesteader.Data;
using Homesteader.Models;
using Microsoft.AspNetCore.Mvc;

namespace Homesteader.Controllers
{
    public class CropController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CropController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var crops = _context.Crops.ToList();
            return View(crops);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Crop crop)
        {
            _context.Crops.Add(crop);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
