using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SkillSwapMVC.Models;

public class RequestsController : Controller
{
    private readonly SkillSwapDbContext _context;

    public RequestsController(SkillSwapDbContext context)
    {
        _context = context;
    }

    // GET: Requests
    public async Task<IActionResult> Index(string searchString)
    {
        var requests = _context.Requests
            .Include(r => r.User)
            .Include(r => r.Skill)
            .AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            requests = requests.Where(r => r.Skill.SkillName.Contains(searchString));
        }

        return View(await requests.ToListAsync());
    }


    // GET: Requests/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var request = await _context.Requests
            .Include(r => r.User)
            .Include(r => r.Skill)
            .FirstOrDefaultAsync(m => m.RequestId == id);

        if (request == null) return NotFound();

        return View(request);
    }

    // GET: Requests/Create
    public IActionResult Create()
    {
        ViewData["UserId"] = new SelectList(_context.Users, "UserId", "Email");
        ViewData["SkillId"] = new SelectList(_context.Skills, "SkillId", "SkillName");
        return View();
    }

    // POST: Requests/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Request request)
    {
        if (ModelState.IsValid)
        {
            _context.Add(request);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["UserId"] = new SelectList(_context.Users, "UserId", "Email", request.UserId);
        ViewData["SkillId"] = new SelectList(_context.Skills, "SkillId", "SkillName", request.SkillId);
        return View(request);
    }

    // GET: Requests/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var request = await _context.Requests.FindAsync(id);
        if (request == null) return NotFound();

        ViewData["UserId"] = new SelectList(_context.Users, "UserId", "Email", request.UserId);
        ViewData["SkillId"] = new SelectList(_context.Skills, "SkillId", "SkillName", request.SkillId);
        return View(request);
    }

    // POST: Requests/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Request request)
    {
        if (id != request.RequestId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(request);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RequestExists(request.RequestId)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }

        ViewData["UserId"] = new SelectList(_context.Users, "UserId", "Email", request.UserId);
        ViewData["SkillId"] = new SelectList(_context.Skills, "SkillId", "SkillName", request.SkillId);
        return View(request);
    }

    // GET: Requests/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var request = await _context.Requests
            .Include(r => r.User)
            .Include(r => r.Skill)
            .FirstOrDefaultAsync(m => m.RequestId == id);

        if (request == null) return NotFound();

        return View(request);
    }

    // POST: Requests/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var request = await _context.Requests.FindAsync(id);
        if (request != null)
        {
            _context.Requests.Remove(request);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool RequestExists(int id)
    {
        return _context.Requests.Any(e => e.RequestId == id);
    }
}
