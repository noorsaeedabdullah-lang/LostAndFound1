
using LostAndFound.Models;
using LostAndFound.Repositories.Base;
using LostAndFound.Repositories.Roles;
using LostAndFound.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize(Roles = "Admin")]
public class RolesController : Controller
{
    private readonly IRepository<Role> _roleRepository;
    private readonly IRoleRepository _specificRoleRepository;

    public RolesController(
        IRepository<Role> roleRepository,
        IRoleRepository specificRoleRepository)
    {
        _roleRepository = roleRepository;
        _specificRoleRepository = specificRoleRepository;
    }

    // GET: Roles
    [Authorize(Policy = PermissionsNames.RoleView)]
    public IActionResult Index()
    {
        var roles = _roleRepository.GetAll();

        return View(roles);
    }

    // GET: Roles/Details/5
    [Authorize(Policy = PermissionsNames.RoleView)]
    public IActionResult Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var role = _roleRepository.GetById(id.Value);

        if (role == null)
        {
            return NotFound();
        }

        return View(role);
    }

    // GET: Roles/Create
    [Authorize(Policy = PermissionsNames.RoleCreate)]
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // POST: Roles/Create
    [Authorize(Policy = PermissionsNames.RoleCreate)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Name")] Role role)
    {
        if (!ModelState.IsValid)
        {
            return View(role);
        }

        _roleRepository.Add(role);

        return RedirectToAction(nameof(Index));
    }

    // GET: Roles/Edit/5
    [Authorize(Policy = PermissionsNames.RoleEdit)]
    [HttpGet]
    public IActionResult Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var role = _roleRepository.GetById(id.Value);

        if (role == null)
        {
            return NotFound();
        }

        return View(role);
    }

    // POST: Roles/Edit/5
    [Authorize(Policy = PermissionsNames.RoleEdit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(
        int? id,
        [Bind("Id,Name")] Role role)
    {
        if (id == null || id != role.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(role);
        }

        var existingRole = _roleRepository.GetById(id.Value);

        if (existingRole == null)
        {
            return NotFound();
        }

        existingRole.Name = role.Name;

        _roleRepository.Update(existingRole);

        return RedirectToAction(nameof(Index));
    }

    // GET: Roles/Delete/5
    [Authorize(Policy = PermissionsNames.RoleDelete)]
    [HttpGet]
    public IActionResult Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var role = _roleRepository.GetById(id.Value);

        if (role == null)
        {
            return NotFound();
        }

        return View(role);
    }

    // POST: Roles/Delete/5
    [Authorize(Policy = PermissionsNames.RoleDelete)]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var role = _roleRepository.GetById(id.Value);

        if (role == null)
        {
            return NotFound();
        }

        _roleRepository.Delete(role);

        return RedirectToAction(nameof(Index));
    }

    // GET: Roles/AssignPermissions/5
    [Authorize(Policy = PermissionsNames.RoleEdit)]
    [HttpGet]
    public IActionResult AssignPermissions(int id)
    {
        var role = _specificRoleRepository.GetRoleWithPermissions(id);

        if (role == null)
        {
            return NotFound();
        }

        ViewBag.AllPermissions =
            _specificRoleRepository.GetAllPermissions().ToList();

        ViewBag.AssignedPermissions =
            role.Permissions?.Select(p => p.Id).ToList()
            ?? new List<int>();

        return View(role);
    }

    // POST: Roles/AssignPermissions/5
    [Authorize(Policy = PermissionsNames.RoleEdit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AssignPermissions(
        int id,
        List<int>? permissionsIds)
    {
        var role = _specificRoleRepository.GetById(id);

        if (role == null)
        {
            return NotFound();
        }

        _specificRoleRepository.AssignPermissions(id, permissionsIds);

        return RedirectToAction(nameof(Index));
    }
}

