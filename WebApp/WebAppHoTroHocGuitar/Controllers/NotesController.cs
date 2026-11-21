
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppHoTroHocGuitar.Models;
using WebAppHoTroHocGuitar.Data;
using WebAppHoTroHocGuitar.Filters;

[SessionAuthorize]

public class NotesController : Controller
{
    
    private readonly AppDbContext _context;

    public NotesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: NOTES
    public async Task<IActionResult> Index()    
    {
        return View(_context.Note_DS());
    }

    // GET: NOTES/Details/5
    public async Task<IActionResult> Details(int? noteid)
    {
        if (noteid == null)
        {
            return NotFound();
        }

        var note = await _context.Notes
            .FirstOrDefaultAsync(m => m.NoteId == noteid);
        if (note == null)
        {
            return NotFound();
        }

        return View(note);
    }

    // GET: NOTES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: NOTES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("NoteId,UserId,TieuDe,NoiDung,NguoiDung")] Note note)
    {
        if (ModelState.IsValid)
        {
            _context.Add(note);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(note);
    }

    // GET: NOTES/Edit/5
    public async Task<IActionResult> Edit(int? noteid)
    {
        if (noteid == null)
        {
            return NotFound();
        }

        var note = await _context.Notes.FindAsync(noteid);
        if (note == null)
        {
            return NotFound();
        }
        return View(note);
    }

    // POST: NOTES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? noteid, [Bind("NoteId,UserId,TieuDe,NoiDung,NguoiDung")] Note note)
    {
        if (noteid != note.NoteId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(note);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!NoteExists(note.NoteId))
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
        return View(note);
    }

    // GET: NOTES/Delete/5
    public async Task<IActionResult> Delete(int? noteid)
    {
        if (noteid == null)
        {
            return NotFound();
        }

        var note = await _context.Notes
            .FirstOrDefaultAsync(m => m.NoteId == noteid);
        if (note == null)
        {
            return NotFound();
        }

        return View(note);
    }

    // POST: NOTES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? noteid)
    {
        var note = await _context.Notes.FindAsync(noteid);
        if (note != null)
        {
            _context.Notes.Remove(note);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool NoteExists(int? noteid)
    {
        return _context.Notes.Any(e => e.NoteId == noteid);
    }
}
