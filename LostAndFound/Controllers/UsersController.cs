
using LostAndFound.Data;
using LostAndFound.Models;
using LostAndFound.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


[Authorize]
public class UsersController : Controller
{
    
    private readonly AppDbContext _context;

    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    // GET: USERS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Users.ToListAsync());
    }

    // GET: USERS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var user = await _context.Users
            .FirstOrDefaultAsync(m => m.Id == id);
        if (user == null)
        {
            return NotFound();
        }

        return View(user);
    }

    // GET: USERS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: USERS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Email,UserName,Password,LostItems")] User user)
    {
        if (ModelState.IsValid)
        {
            _context.Add(user);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(user);
    }

    // GET: USERS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return NotFound();
        }
        return View(user);
    }

    // POST: USERS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Name,Email,UserName,Password,LostItems")] User user)
    {
        if (id != user.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(user);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(user.Id))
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
        return View(user);
    }

    // GET: USERS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var user = await _context.Users
            .FirstOrDefaultAsync(m => m.Id == id);
        if (user == null)
        {
            return NotFound();
        }

        return View(user);
    }

    // POST: USERS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user != null)
        {
            _context.Users.Remove(user);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool UserExists(int? id)
    {
        return _context.Users.Any(e => e.Id == id);
    }

    [Authorize(Policy = PermissionsNames.RoleEdit)]
    [HttpGet]
    public IActionResult AssignRoles(int Id)
    {
        User? user = _context.Users.Include(u => u.Roles).FirstOrDefault(u => u.Id == Id);

        if (user == null)
        {
            return NotFound();
        }

        List<Role> roles = _context.Roles.ToList();
        ViewBag.AllRoles = roles;

        ViewBag.AssignedRoles = user.Roles.Select(r => r.Id).ToList();

        return View(user);
    }

    [Authorize(Policy = PermissionsNames.RoleEdit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AssignRoles(int Id, List<int> RolesIds)
    {
        User? user = _context.Users
            .Include(u => u.Roles)
            .FirstOrDefault(u => u.Id == Id);

        if (user == null)
        {
            return NotFound();
        }

        user.Roles.Clear();

        if (RolesIds != null && RolesIds.Any())
        {
            List<Role> selectedRoles = _context.Roles
                .Where(r => RolesIds.Contains(r.Id))
                .ToList();

            foreach (Role role in selectedRoles)
            {
                user.Roles.Add(role);
            }
        }

        _context.SaveChanges();

        return RedirectToAction("Index");
    }
}
