using LostAndFound.Data;
using LostAndFound.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class LostItemsController : Controller
{
    private readonly AppDbContext _dbContext;

    public LostItemsController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // INDEX
    [HttpGet]
    public IActionResult Index()
    {
        var lostItems = _dbContext.LostItems
            .Include(l => l.Category)
            .ToList();

        return View(lostItems);
    }

    // CREATE GET
    [HttpGet]
    public IActionResult Create()
    {
        LoadCategories();
        ViewData["Locations"] =_dbContext.Locations.ToList();
        ViewData["StatusHistories"] = _dbContext.StatusHistories.ToList();

        return View();
    }

    // CREATE POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(LostItem item)
    {
        if (!ModelState.IsValid)
        {
            LoadCategories();
            return View(item);
        }

        _dbContext.LostItems.Add(item);
        _dbContext.SaveChanges();
        return RedirectToAction("Index");
    }

    // DETAILS
    [HttpGet]
    public IActionResult Details(int id)
    {
        var item = _dbContext.LostItems
            .Include(x => x.Category)
            .FirstOrDefault(x => x.Id == id);

        if (item == null)
            return NotFound();

        return View(item);
    }

    // EDIT GET
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var item = _dbContext.LostItems.Find(id);

        if (item == null)
            return NotFound();

        ViewBag.CategoryId = new SelectList(_dbContext.Categories, "Id", "Name", item.CategoryId);

        return View(item);
    }

    // EDIT POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(LostItem item)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.CategoryId = new SelectList(_dbContext.Categories, "Id", "Name", item.CategoryId);
            return View(item);
        }

        _dbContext.LostItems.Update(item);
        _dbContext.SaveChanges();

        return RedirectToAction("Index");
    }

    // DELETE GET
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var item = _dbContext.LostItems.FirstOrDefault(x => x.Id == id);

        if (item == null)
            return NotFound();

        return View(item);
    }

    // DELETE POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var item = _dbContext.LostItems.FirstOrDefault(x => x.Id == id);

        if (item == null)
            return NotFound();

        _dbContext.LostItems.Remove(item);
        _dbContext.SaveChanges();

        return RedirectToAction("Index");
    }

    // SEARCH
    [HttpGet]
    public IActionResult Search()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Search(LostItem item)
    {
        var result = _dbContext.LostItems
            .FirstOrDefault(x => x.City == item.City);

        if (result == null)
            return NotFound();

        return RedirectToAction("Details", new { id = result.Id });
    }

    // LOAD CATEGORIES
    private void LoadCategories()
    {
        var categories = _dbContext.Categories.ToList();
        ViewBag.CategoryId = new SelectList(categories, "Id", "Name");
    }
}
