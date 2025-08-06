using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SkillSwapMVC.Models;

public class OffersController : Controller
{
    private readonly SkillSwapDbContext _context;

    public OffersController(SkillSwapDbContext context)
    {
        _context = context;
    }

    // GET: Offers
    public async Task<IActionResult> Index()
    {
        var offers = _context.Offers
            .Include(o => o.Skill)
            .Include(o => o.User);
        return View(await offers.ToListAsync());
    }

    // GET: Offers/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var offer = await _context.Offers
            .Include(o => o.Skill)
            .Include(o => o.User)
            .FirstOrDefaultAsync(m => m.OfferId == id);

        if (offer == null) return NotFound();

        return View(offer);
    }

    // GET: Offers/Create
    public IActionResult Create()
    {
        ViewData["SkillId"] = new SelectList(_context.Skills, "SkillId", "SkillName");
        ViewData["UserId"] = new SelectList(_context.Users, "UserId", "Email");
        return View();
    }

    // POST: Offers/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Offer offer)
    {
        if (ModelState.IsValid)
        {
            _context.Add(offer);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["SkillId"] = new SelectList(_context.Skills, "SkillId", "SkillName", offer.SkillId);
        ViewData["UserId"] = new SelectList(_context.Users, "UserId", "Email", offer.UserId);
        return View(offer);
    }

    // GET: Offers/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var offer = await _context.Offers.FindAsync(id);
        if (offer == null) return NotFound();

        ViewData["SkillId"] = new SelectList(_context.Skills, "SkillId", "SkillName", offer.SkillId);
        ViewData["UserId"] = new SelectList(_context.Users, "UserId", "Email", offer.UserId);
        return View(offer);
    }

    // POST: Offers/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Offer offer)
    {
        if (id != offer.OfferId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(offer);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OfferExists(offer.OfferId)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }

        ViewData["SkillId"] = new SelectList(_context.Skills, "SkillId", "SkillName", offer.SkillId);
        ViewData["UserId"] = new SelectList(_context.Users, "UserId", "Email", offer.UserId);
        return View(offer);
    }

    // GET: Offers/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var offer = await _context.Offers
            .Include(o => o.Skill)
            .Include(o => o.User)
            .FirstOrDefaultAsync(m => m.OfferId == id);

        if (offer == null) return NotFound();

        return View(offer);
    }

    // POST: Offers/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var offer = await _context.Offers.FindAsync(id);
        if (offer != null)
        {
            _context.Offers.Remove(offer);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool OfferExists(int id)
    {
        return _context.Offers.Any(e => e.OfferId == id);
    }
}
