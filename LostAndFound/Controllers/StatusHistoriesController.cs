
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LostAndFound.Models;
using LostAndFound.Data;

public class StatusHistoriesController : Controller
{
    private readonly AppDbContext _context;

    public StatusHistoriesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: STATUSHISTORYS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.StatusHistories.ToListAsync());
    }

    // GET: STATUSHISTORYS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var statushistory = await _context.StatusHistories
            .FirstOrDefaultAsync(m => m.Id == id);
        if (statushistory == null)
        {
            return NotFound();
        }

        return View(statushistory);
    }

    // GET: STATUSHISTORYS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: STATUSHISTORYS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,StatusName,StatusDate,LostItems")] StatusHistory statushistory)
    {
        if (ModelState.IsValid)
        {
            _context.Add(statushistory);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(statushistory);
    }

    // GET: STATUSHISTORYS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var statushistory = await _context.StatusHistories.FindAsync(id);
        if (statushistory == null)
        {
            return NotFound();
        }
        return View(statushistory);
    }

    // POST: STATUSHISTORYS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,StatusName,StatusDate,LostItems")] StatusHistory statushistory)
    {
        if (id != statushistory.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(statushistory);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StatusHistoryExists(statushistory.Id))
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
        return View(statushistory);
    }

    // GET: STATUSHISTORYS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var statushistory = await _context.StatusHistories
            .FirstOrDefaultAsync(m => m.Id == id);
        if (statushistory == null)
        {
            return NotFound();
        }

        return View(statushistory);
    }

    // POST: STATUSHISTORYS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var statushistory = await _context.StatusHistories.FindAsync(id);
        if (statushistory != null)
        {
            _context.StatusHistories.Remove(statushistory);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool StatusHistoryExists(int? id)
    {
        return _context.StatusHistories.Any(e => e.Id == id);
    }
}
