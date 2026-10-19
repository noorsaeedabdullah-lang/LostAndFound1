using LostAndFound.Models;
using LostAndFound.Repositories.Base;
using LostAndFound.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

public class PermissionsController : Controller
{
    private readonly IRepository<Permission> _permissionRepository;


public PermissionsController(IRepository<Permission> permissionRepository)
    {
        _permissionRepository = permissionRepository;
    }

    // GET: PERMISSIONS
    public IActionResult Index()
    {
        var permissions = _permissionRepository.GetAll();
        return View(permissions);
    }

    // GET: PERMISSIONS/Details/5
    public IActionResult Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var permission = _permissionRepository.GetById(id.Value);

        if (permission == null)
        {
            return NotFound();
        }

        return View(permission);
    }

    // GET: PERMISSIONS/Create
    [Authorize(Policy = PermissionsNames.PermissionCreate)]
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // POST: PERMISSIONS/Create
    [Authorize(Policy = PermissionsNames.PermissionCreate)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Name")] Permission permission)
    {
        if (!ModelState.IsValid)
        {
            return View(permission);
        }

        _permissionRepository.Add(permission);

        return RedirectToAction(nameof(Index));
    }

    // GET: PERMISSIONS/Edit/5
    [Authorize(Policy = PermissionsNames.PermissionEdit)]
    [HttpGet]
    public IActionResult Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var permission = _permissionRepository.GetById(id.Value);

        if (permission == null)
        {
            return NotFound();
        }

        return View(permission);
    }

    // POST: PERMISSIONS/Edit/5
    [Authorize(Policy = PermissionsNames.PermissionEdit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int? id, [Bind("Id,Name")] Permission permission)
    {
        if (id == null || id != permission.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(permission);
        }

        var existingPermission = _permissionRepository.GetById(id.Value);

        if (existingPermission == null)
        {
            return NotFound();
        }

        existingPermission.Name = permission.Name;

        _permissionRepository.Update(existingPermission);

        return RedirectToAction(nameof(Index));
    }

    // GET: PERMISSIONS/Delete/5
    [Authorize(Policy = PermissionsNames.PermissionDelete)]
    [HttpGet]
    public IActionResult Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var permission = _permissionRepository.GetById(id.Value);

        if (permission == null)
        {
            return NotFound();
        }

        return View(permission);
    }

    // POST: PERMISSIONS/Delete/5
    [Authorize(Policy = PermissionsNames.PermissionDelete)]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var permission = _permissionRepository.GetById(id.Value);

        if (permission == null)
        {
            return NotFound();
        }

        _permissionRepository.Delete(permission);

        return RedirectToAction(nameof(Index));
    }


}
