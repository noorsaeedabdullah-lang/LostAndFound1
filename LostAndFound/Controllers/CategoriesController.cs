using LostAndFound.Data;
using LostAndFound.Models;
using LostAndFound.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;




public class CategoriesController : Controller
{
    private readonly AppDbContext _context;

    public CategoriesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: Categories
   
    public IActionResult Index()
    {
        var categories = _context.Categories.ToList();
        return View(categories);
    }

    // GET: Categories/Details/5
    public IActionResult Details(int? id)
    {
        if (id == null)
            return NotFound();

        var category = _context.Categories
            .Include(c => c.LostItems)
            .FirstOrDefault(c => c.Id == id);

        if (category == null)
            return NotFound();

        return View(category);
    }

    // GET: Categories/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Categories/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Category category)
    {
        if (!ModelState.IsValid)
            return View(category);

        _context.Categories.Add(category);
        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    // GET: Categories/Edit/5
    public IActionResult Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var category = _context.Categories.Find(id);
        if (category == null)
            return NotFound();

        return View(category);
    }

    // POST: Categories/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Category category)
    {
        if (id != category.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(category);

        _context.Update(category);
        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    // GET: Categories/Delete/5
    public IActionResult Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var category = _context.Categories.Find(id);
        if (category == null)
            return NotFound();

        return View(category);
    }

    // POST: Categories/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int? id)
    {
        var category = _context.Categories.Find(id);

        if (category != null)
            _context.Categories.Remove(category);

        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
}
