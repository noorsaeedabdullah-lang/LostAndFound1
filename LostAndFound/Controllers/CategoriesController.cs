using LostAndFound.Data;
using LostAndFound.Models;
using LostAndFound.Repositories.Base;
using LostAndFound.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;





public class CategoriesController : Controller
{
    //private readonly AppDbContext _context;
    private readonly IRepository<Category> _categoryRepository;

    public CategoriesController( IRepository<Category> categoryRepository)
    {
        //  _context = context;
        _categoryRepository = categoryRepository;
    }

    // GET: Categories

    public IActionResult Index()
    {
        // var categories = _context.Categories.ToList();
        //var category = _categoryRepository.GetAll();
        return View(_categoryRepository.GetAll());
    }

    // GET: Categories/Details/5
    public IActionResult Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var category = _categoryRepository.GetById(id.Value);

        if (category == null)
        {
            return NotFound();
        }

        return View(category);
    }

    // GET: Categories/Create
    [Authorize(Policy = PermissionsNames.CategoryCreate)]
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // POST: Categories/Create
    [Authorize(Policy = PermissionsNames.CategoryCreate)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Category category)
    {
        if (ModelState.IsValid)
        {
            _categoryRepository.Add(category);
            return RedirectToAction(nameof(Index));
        }

        return View(category);
    }

    // GET: Categories/Edit/5
    [Authorize(Policy = PermissionsNames.CategoryEdit)]
    [HttpGet]
    public IActionResult Edit(int id)
    {

        var category = _categoryRepository.GetById(id);
        if (category == null)
        {
            return NotFound();
        }
        return View(category);
    }


    // POST: Categories/Edit/5
    [Authorize(Policy = PermissionsNames.CategoryEdit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Category category)
    {
        if (id != category.Id)
        {
            return NotFound();
        }
if (!ModelState.IsValid)
        {
            return View(category);
        }

        var existingCategory = _categoryRepository.GetById(id);

        if (existingCategory == null)
        {
            return NotFound();
        }

        existingCategory.Name = category.Name;

        _categoryRepository.Update(existingCategory);

        return RedirectToAction(nameof(Index));

}

    // GET: Categories/Delete/5
    [Authorize(Policy = PermissionsNames.CategoryDelete)]
    [HttpGet]
  
    public IActionResult Delete(int id)
    {
       
        var category = _categoryRepository.GetById(id);
        if (category == null)
        {
            return NotFound();
        }

        return View(category);
    }
    // POST: Categories/Delete/5
    [Authorize(Policy = PermissionsNames.CategoryDelete)]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var category = _categoryRepository.GetById(id);
        if (category == null)
        {
            return NotFound();
            
        }
        _categoryRepository.Delete(category);

        return RedirectToAction(nameof(Index));
    }

}

