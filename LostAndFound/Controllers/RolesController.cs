
using LostAndFound.Data;
using LostAndFound.Models;
using LostAndFound.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;



[Authorize(Roles = "Admin")]
public class RolesController : Controller
{

    private readonly AppDbContext _context;

    public RolesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: ROLES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Roles.ToListAsync());
    }

    // GET: ROLES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var role = await _context.Roles
            .FirstOrDefaultAsync(m => m.Id == id);
        if (role == null)
        {
            return NotFound();
        }

        return View(role);
    }

    // GET: ROLES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ROLES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Permissions,Users")] Role role)
    {
        if (ModelState.IsValid)
        {
            _context.Add(role);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(role);
    }

    // GET: ROLES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var role = await _context.Roles.FindAsync(id);
        if (role == null)
        {
            return NotFound();
        }
        return View(role);
    }

    // POST: ROLES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Name,Permissions,Users")] Role role)
    {
        if (id != role.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(role);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RoleExists(role.Id))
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
        return View(role);
    }

    // GET: ROLES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var role = await _context.Roles
            .FirstOrDefaultAsync(m => m.Id == id);
        if (role == null)
        {
            return NotFound();
        }

        return View(role);
    }

    // POST: ROLES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var role = await _context.Roles.FindAsync(id);
        if (role != null)
        {
            _context.Roles.Remove(role);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool RoleExists(int? id)
    {
        return _context.Roles.Any(e => e.Id == id);
    }



    [Authorize(Policy = PermissionsNames.RoleEdit)]
    [HttpGet]
    public IActionResult AssignPermissions(int Id) 
    {
        Role? role = _context.Roles.Include(r => r.Permissions).FirstOrDefault(r => r.Id == Id);

        if (role == null)
        {
            return NotFound();
        }

        List<Permission> permissions = _context.Permissions.ToList();
        ViewBag.AllPermissions = permissions;

        ViewBag.AssignedPermissions = role.Permissions.Select(p => p.Id).ToList();

        return View(role);
    }
    [Authorize(Policy = PermissionsNames.RoleEdit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AssignPermissions(int Id, List<int> permissionsIds)
    {
        Role? role = _context.Roles.Include(r => r.Permissions).FirstOrDefault(r => r.Id == Id);
        if (role == null)
        {
            return NotFound();
        }
        role.Permissions.Clear();

        List<Permission> selectedPermissions =
                          _context.Permissions.Where(p => permissionsIds.Contains(p.Id)).ToList();
        foreach (Permission permission in selectedPermissions)
        {
            role.Permissions.Add(permission);
        }
        _context.SaveChanges();

        return RedirectToAction("Index");
    }

}
