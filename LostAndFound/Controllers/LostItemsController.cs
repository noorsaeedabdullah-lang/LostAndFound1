using LostAndFound.Data;
using LostAndFound.Models;
using LostAndFound.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;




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
            .Include(l => l.User)   // عرض اسم المستخدم
            .ToList();

        return View(lostItems);
    }

    // CREATE GET
    [Authorize(Policy = PermissionsNames.LostItemCreate)]
    [HttpGet]
    public IActionResult Create()
    {
        LoadCategories();
        ViewBag.AllTags = _dbContext.Tags.ToList();
        ViewBag.Users = _dbContext.Users.ToList();   // تحميل المستخدمين
        return View();
    }

    // CREATE POST
    [Authorize(Policy = PermissionsNames.LostItemCreate)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(LostItem item, List<int> tagsIds)
    {
        if (!ModelState.IsValid)
        {
            LoadCategories();
            ViewBag.AllTags = _dbContext.Tags.ToList();
            //ViewBag.Users = _dbContext.Users.ToList();
            return View(item);
        }

        // ربط البلاغ بالمستخدم المسجّل دخول
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        item.UserId = userId;

        _dbContext.LostItems.Add(item);
        _dbContext.SaveChanges();

        // إضافة التاقات
        if (tagsIds != null && tagsIds.Any())
        {
            var selectedTags = _dbContext.Tags
                .Where(t => tagsIds.Contains(t.Id))
                .ToList();

            item.Tags = selectedTags;
            _dbContext.SaveChanges();
        }

        return RedirectToAction("Index");
    }

    // DETAILS
    [HttpGet]
    public IActionResult Details(int id)
    {
        var item = _dbContext.LostItems
            .Include(x => x.Category)
            .Include(x => x.Tags)
            .Include(x => x.User)   // عرض صاحب البلاغ
            .FirstOrDefault(x => x.Id == id);

        if (item == null)
            return NotFound();

        return View(item);
    }

    // EDIT GET
    [Authorize(policy:PermissionsNames.LostItemEdit)]
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var item = _dbContext.LostItems
            .Include(i => i.Tags)
            .FirstOrDefault(i => i.Id == id);

        if (item == null)
            return NotFound();

        LoadCategories();
        ViewBag.AllTags = _dbContext.Tags.ToList();
        ViewBag.AssignedTags = item.Tags.Select(t => t.Id).ToList();
       

        return View(item);
    }

    // EDIT POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, LostItem item, List<int> tagsIds)
    {
        if (id != item.Id)
            return NotFound();

        if (!ModelState.IsValid)
        {
            LoadCategories();
            ViewBag.AllTags = _dbContext.Tags.ToList();
            ViewBag.AssignedTags = tagsIds;
            ViewBag.Users = _dbContext.Users.ToList();
            return View(item);
        }

        var existingItem = _dbContext.LostItems
            .Include(i => i.Tags)
            .FirstOrDefault(i => i.Id == id);

        if (existingItem == null)
            return NotFound();

        // تحديث الخصائص الأساسية
        existingItem.ItemName = item.ItemName;
        existingItem.Location = item.Location;
        existingItem.City = item.City;
        existingItem.DateReported = item.DateReported;
        existingItem.Description = item.Description;
        existingItem.Status = item.Status;
        existingItem.CategoryId = item.CategoryId;
        

        // تحديث التاقات
        existingItem.Tags.Clear();

        if (tagsIds != null && tagsIds.Any())
        {
            var selectedTags = _dbContext.Tags
                .Where(t => tagsIds.Contains(t.Id))
                .ToList();

            foreach (var tag in selectedTags)
            {
                existingItem.Tags.Add(tag);
            }
        }

        _dbContext.SaveChanges();

        return RedirectToAction("Index");
    }

    // DELETE GET

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var item = _dbContext.LostItems
            .Include(i => i.User)
            .FirstOrDefault(x => x.Id == id);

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

    // ASSIGN TAGS - GET
    [HttpGet]
    public IActionResult AssignTags(int id)
    {
        var item = _dbContext.LostItems
            .Include(i => i.Tags)
            .FirstOrDefault(i => i.Id == id);

        if (item == null)
            return NotFound();

        ViewBag.AllTags = _dbContext.Tags.ToList();
        ViewBag.AssignedTags = item.Tags.Select(t => t.Id).ToList();

        return View(item);
    }

    // ASSIGN TAGS - POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AssignTags(int id, List<int> tagsIds)
    {
        var item = _dbContext.LostItems
            .Include(i => i.Tags)
            .FirstOrDefault(i => i.Id == id);

        if (item == null)
            return NotFound();

        // حذف التاقات القديمة
        item.Tags.Clear();

        // إضافة التاقات الجديدة
        if (tagsIds != null && tagsIds.Any())
        {
            var selectedTags = _dbContext.Tags
                .Where(t => tagsIds.Contains(t.Id))
                .ToList();

            foreach (var tag in selectedTags)
            {
                item.Tags.Add(tag);
            }
        }

        _dbContext.SaveChanges();

        return RedirectToAction("Details", new { id = item.Id });
    }

}
