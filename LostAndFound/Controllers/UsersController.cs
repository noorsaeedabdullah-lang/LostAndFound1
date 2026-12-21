using LostAndFound.Models;
using LostAndFound.Repositories.Base;
using LostAndFound.Repositories.Users;
using LostAndFound.Security;
using LostAndFound.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly IRepository<User> _userRepository;
    private readonly IUserRepository _specificUserRepository;
    private readonly PasswordService _passwordService;

public UsersController(
    IRepository<User> userRepository,
    IUserRepository specificUserRepository,
    PasswordService passwordService)
    {
        _userRepository = userRepository;
        _specificUserRepository = specificUserRepository;
        _passwordService = passwordService;
    }

    // GET: Users
    public IActionResult Index()
    {
        var users = _userRepository.GetAll();
        return View(users);
    }

    // GET: Users/Details/5
    public IActionResult Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var user = _userRepository.GetById(id.Value);

        if (user == null)
        {
            return NotFound();
        }

        return View(user);
    }

    // GET: Users/Create
    [Authorize(Policy = PermissionsNames.UserCreate)]
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // POST: Users/Create
    [Authorize(Policy = PermissionsNames.UserCreate)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Name,Email,UserName,Password")] User user)
    {
        if (!ModelState.IsValid)
        {
            return View(user);
        }

        user.Password = _passwordService.Hash(user, user.Password);
        _userRepository.Add(user);

        return RedirectToAction(nameof(Index));
    }

    // GET: Users/Edit/5
    [Authorize(Policy = PermissionsNames.UserEdit)]
    [HttpGet]
    public IActionResult Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var user = _userRepository.GetById(id.Value);

        if (user == null)
        {
            return NotFound();
        }

        return View(user);
    }

    // POST: Users/Edit/5
    [Authorize(Policy = PermissionsNames.UserEdit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int? id, [Bind("Id,Name,Email,UserName,Password")] User user)
    {
        if (id == null || id != user.Id)
        {
            return NotFound();
        }

        // password is optional on edit: leave it empty to keep the current one
        ModelState.Remove(nameof(LostAndFound.Models.User.Password));

        if (!ModelState.IsValid)
        {
            return View(user);
        }

        var existingUser = _userRepository.GetById(id.Value);

        if (existingUser == null)
        {
            return NotFound();
        }

        existingUser.Name = user.Name;
        existingUser.Email = user.Email;
        existingUser.UserName = user.UserName;
        if (!string.IsNullOrWhiteSpace(user.Password))
        {
            existingUser.Password = _passwordService.Hash(existingUser, user.Password);
        }

        _userRepository.Update(existingUser);

        return RedirectToAction(nameof(Index));
    }

    // GET: Users/Delete/5
    [Authorize(Policy = PermissionsNames.UserDelete)]
    [HttpGet]
    public IActionResult Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var user = _userRepository.GetById(id.Value);

        if (user == null)
        {
            return NotFound();
        }

        return View(user);
    }

    // POST: Users/Delete/5
    [Authorize(Policy = PermissionsNames.UserDelete)]
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var user = _userRepository.GetById(id.Value);

        if (user == null)
        {
            return NotFound();
        }

        _userRepository.Delete(user);

        return RedirectToAction(nameof(Index));
    }

    // GET: Users/AssignRoles/5
    [Authorize(Policy = PermissionsNames.RoleEdit)]
    [HttpGet]
    public IActionResult AssignRoles(int id)
    {
        var user = _specificUserRepository.GetUserWithRoles(id);

        if (user == null)
        {
            return NotFound();
        }

        ViewBag.AllRoles = _specificUserRepository.GetAllRoles().ToList();

        ViewBag.AssignedRoles = user.Roles?
            .Select(r => r.Id)
            .ToList() ?? new List<int>();

        return View(user);
    }

    // POST: Users/AssignRoles/5
    [Authorize(Policy = PermissionsNames.RoleEdit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AssignRoles(int id, List<int> RolesIds)
    {
        var user = _specificUserRepository.GetUserWithRoles(id);

        if (user == null)
        {
            return NotFound();
        }

        _specificUserRepository.AssignRoles(id, RolesIds);

        return RedirectToAction(nameof(Index));
    }


}
