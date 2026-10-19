

using LostAndFound.Models;
using LostAndFound.Repositories.Base;
using LostAndFound.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;





public class TagsController : Controller
{
    //private readonly AppDbContext _context;
    private readonly IRepository<Tag> _tagRepository;
    public TagsController(IRepository<Tag> tagRepository)
    {
        // _context = context;
        _tagRepository = tagRepository;

    }

    // GET: TAGS
    public IActionResult Index()    
    {
        var tags = _tagRepository.GetAll();
        return View(tags);
    }

    // GET: TAGS/Details/5
    public IActionResult Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tag = _tagRepository.GetById(id.Value);
        if (tag == null)
        {
            return NotFound();
        }

        return View(tag);
    }

    // GET: TAGS/Create
    [Authorize(Policy = PermissionsNames.TagCreate)]
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // POST: TAGS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [Authorize(Policy = PermissionsNames.TagCreate)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Name")] Tag tag)
    {
        if (!ModelState.IsValid)
        {
            return View(tag);
        }


_tagRepository.Add(tag);

        return RedirectToAction(nameof(Index));


}


    // GET: TAGS/Edit/5
    [Authorize(Policy = PermissionsNames.TagEdit)]
    public IActionResult Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tag = _tagRepository.GetById(id.Value);
        if (tag == null)
        {
            return NotFound();
        }
        return View(tag);
    }

    // POST: TAGS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [Authorize(Policy = PermissionsNames.TagEdit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int? id, [Bind("Id,Name")] Tag tag)
    {
        if (id == null || id != tag.Id)
        { 
            return NotFound(); 
        }

        if (!ModelState.IsValid)
        { 
            return View(tag);
        }
        var existingTag = _tagRepository.GetById(id.Value); 
        if (existingTag == null) 
        { 
            return NotFound(); 
        }
        existingTag.Name = tag.Name;

        _tagRepository.Update(existingTag); 
        return RedirectToAction(nameof(Index));
    }

    // GET: TAGS/Delete/5
    [Authorize(Policy = PermissionsNames.TagDelete)]
    public  IActionResult Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tag = _tagRepository.GetById(id.Value);

        if (tag == null)
        {
            return NotFound();
        }

        return View(tag);
    }

    // POST: TAGS/Delete/5
    [Authorize(Policy = PermissionsNames.TagDelete)]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int? id)
    {
        if (id == null) 
        { 
            return NotFound(); 
        }
        var tag = _tagRepository.GetById(id.Value); 
        if (tag == null) 
        { 
            return NotFound();
        }
        _tagRepository.Delete(tag);
        
        return RedirectToAction(nameof(Index));
    }

  
}
