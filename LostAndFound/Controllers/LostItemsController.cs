using LostAndFound.Data;
using LostAndFound.Models;
using Microsoft.AspNetCore.Mvc;

namespace LostAndFound.Controllers
{
    public class LostItemsController : Controller
    {
        private readonly AppDbContext _dbContext;

        public LostItemsController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult Index()
        {
            List<LostItem> lostItems = _dbContext.LostItems.ToList();

            return View(lostItems);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(LostItem item)
        {
            _dbContext.LostItems.Add(item);
            _dbContext.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}