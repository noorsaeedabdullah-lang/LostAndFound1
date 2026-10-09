
using LostAndFound.Data;
using LostAndFound.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;




public class PermissionsController : Controller
{
    private readonly AppDbContext _context;

    public PermissionsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: PERMISSIONS/////
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Permissions.ToListAsync());
    }

    // GET: PERMISSIONS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var permission = await _context.Permissions
            .FirstOrDefaultAsync(m => m.Id == id);
        if (permission == null)
        {
            return NotFound();
        }

        return View(permission);
    }

    // GET: PERMISSIONS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PERMISSIONS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Roles")] Permission permission)
    {
        if (ModelState.IsValid)
        {
            _context.Add(permission);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(permission);
    }

    // GET: PERMISSIONS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var permission = await _context.Permissions.FindAsync(id);
        if (permission == null)
        {
            return NotFound();
        }
        return View(permission);
    }

    // POST: PERMISSIONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Name,Roles")] Permission permission)
    {
        if (id != permission.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(permission);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PermissionExists(permission.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(permission);
    }

    // GET: PERMISSIONS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var permission = await _context.Permissions
            .FirstOrDefaultAsync(m => m.Id == id);
        if (permission == null)
        {
            return NotFound();
        }

        return View(permission);
    }

    // POST: PERMISSIONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var permission = await _context.Permissions.FindAsync(id);
        if (permission != null)
        {
            _context.Permissions.Remove(permission);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool PermissionExists(int? id)
    {
        return _context.Permissions.Any(e => e.Id == id);
    }
}
