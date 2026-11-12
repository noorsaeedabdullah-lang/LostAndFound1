
using LostAndFound.Models;
using LostAndFound.Repositories.Base;
using LostAndFound.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using LostAndFound.Repositories.LostItems;
using LostAndFound.Services;





public class LostItemsController : Controller
{

    //  private readonly AppDbContext _dbContext;

    private readonly ILostItemRepository _lostItemRepository;
    private readonly IRepository<Category> _categoryRepository;
    private readonly IRepository<Tag> _tagRepository;
    private readonly IRepository<User> _userRepository;
    private readonly ImageService _imageService;

    public LostItemsController(ILostItemRepository lostItemRepository,
                               IRepository<Category> categoryRepository,
                               IRepository<Tag> tagRepository,
                               IRepository<User> userRepository,
                               ImageService imageService)
    {
        _lostItemRepository = lostItemRepository;
        _categoryRepository = categoryRepository;
        _tagRepository = tagRepository;
        _userRepository = userRepository;
        _imageService = imageService;

    }


    // INDEX

    [HttpGet]
    public IActionResult Index()
    {
        var lostItems = _lostItemRepository.GetAllLostItemsWithCategoryAndUser().ToList();

        //.Include(l => l.User)   // عرض اسم المستخدم
        //.ToList();

        return View(lostItems);
    }

    // CREATE GET
    [Authorize(Policy = PermissionsNames.LostItemCreate)]
    [HttpGet]
    public IActionResult Create()
    {
        LoadCategories();
        ViewBag.AllTags = _tagRepository.GetAll().ToList();
        ViewBag.Users = _userRepository.GetAll().ToList();  // تحميل المستخدمين
        return View();
    }

    // CREATE POST
    [Authorize(Policy = PermissionsNames.LostItemCreate)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        LostItem item,
        List<int> tagsIds,
        IFormFile? image)
    {
        if (!ModelState.IsValid)
        {
            LoadCategories();
            ViewBag.AllTags = _tagRepository.GetAll().ToList();
            ViewBag.Users = _userRepository.GetAll().ToList();

            return View(item);
        }

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null ||
            !int.TryParse(userIdClaim.Value, out int userId))
        {
            return Forbid();
        }

        string? savedImageUrl = null;

        try
        {
            if (image != null && image.Length > 0)
            {
                savedImageUrl = await _imageService.SaveImageAsync(image);
                item.ImageUrl = savedImageUrl;
            }

            _lostItemRepository.CreateWithTags(item, tagsIds, userId);

            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            // حذف الصورة التي حُفظت إذا فشلت العملية اللاحقة.
            if (savedImageUrl != null)
            {
                _imageService.DeleteImage(savedImageUrl);
            }

            ModelState.AddModelError("image", ex.Message);

            LoadCategories();
            ViewBag.AllTags = _tagRepository.GetAll().ToList();
            ViewBag.Users = _userRepository.GetAll().ToList();

            return View(item);
        }
        catch
        {
            if (savedImageUrl != null)
            {
                _imageService.DeleteImage(savedImageUrl);
            }

            throw;
        }
    }


    [HttpGet]
    public IActionResult Details(int id)
    {
        var item = _lostItemRepository.GetDetailsById(id);

        if (item == null)
        {
            return NotFound();
        }

        return View(item);
    }

    // EDIT GET
    [Authorize(Policy = PermissionsNames.LostItemEdit)]
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var item = _lostItemRepository.GetWithTagsById(id);

        if (item == null)
            return NotFound();

        LoadCategories();
        ViewBag.AllTags = _tagRepository.GetAll().ToList();
        ViewBag.AssignedTags = item.Tags?.Select(t => t.Id)
                                         .ToList() ?? new List<int>();
        return View(item);
    }


    // EDIT POST
    [Authorize(Policy = PermissionsNames.LostItemEdit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, LostItem item, List<int> tagsIds, IFormFile? image)
    {
        if (id != item.Id)
            return NotFound();

        if (!ModelState.IsValid)
        {
            LoadCategories();
            ViewBag.AllTags = _tagRepository.GetAll().ToList();
            ViewBag.AssignedTags = tagsIds ?? new List<int>();
            ViewBag.Users = _userRepository.GetAll().ToList();
            return View(item);
        }

        string? savedImageUrl = null;

        try
        {
            // إذا تم رفع صورة جديدة
            if (image != null && image.Length > 0)
            {
                savedImageUrl = await _imageService.SaveImageAsync(image);
                item.ImageUrl = savedImageUrl; // هذا هو المطلوب لـ UpdateWithTags
            }

            bool updated = _lostItemRepository.UpdateWithTags(id, item, tagsIds);

            if (!updated)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            if (savedImageUrl != null)
                _imageService.DeleteImage(savedImageUrl);

            ModelState.AddModelError("image", ex.Message);

            LoadCategories();
            ViewBag.AllTags = _tagRepository.GetAll().ToList();
            ViewBag.AssignedTags = tagsIds ?? new List<int>();
            ViewBag.Users = _userRepository.GetAll().ToList();

            return View(item);
        }
        catch
        {
            if (savedImageUrl != null)
                _imageService.DeleteImage(savedImageUrl);

            throw;
        }
    }


    // DELETE GET
    [Authorize(Policy = PermissionsNames.LostItemDelete)]
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var item = _lostItemRepository.GetWithUserById(id);
        if (item == null)
        {
            return NotFound();
        }

        return View(item);
    }

    // DELETE POST
    [Authorize(Policy = PermissionsNames.LostItemDelete)]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        bool deleted = _lostItemRepository.DeleteById(id);

        if (!deleted)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));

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
        var result = _lostItemRepository.GetByCity(item.City);

        if (result == null)
        {
            return NotFound();
        }


        return RedirectToAction(nameof(Details), new { id = result.Id });
    }

    // LOAD CATEGORIES
    private void LoadCategories()
    {
        var categories = _categoryRepository.GetAll();
        ViewBag.CategoryId = new SelectList(categories, "Id", "Name");
    }

    // ASSIGN TAGS - GET
    [Authorize(Policy = PermissionsNames.LostItemAssignTags)]
    [HttpGet]
    public IActionResult AssignTags(int id)
    {
        var item = _lostItemRepository.GetWithTagsById(id);

        if (item == null)
        {
            return NotFound();
        }


        ViewBag.AllTags = _tagRepository.GetAll().ToList();
        ViewBag.AssignedTags = item.Tags?.Select(t => t.Id).ToList() ?? new List<int>();

        return View(item);
    }

    // ASSIGN TAGS - POST
    [Authorize(Policy = PermissionsNames.LostItemAssignTags)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AssignTags(int id, List<int> tagsIds)
    {
        bool assigned = _lostItemRepository.AssignTags(id, tagsIds);

        if (!assigned)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Details), new { id });

    }

}