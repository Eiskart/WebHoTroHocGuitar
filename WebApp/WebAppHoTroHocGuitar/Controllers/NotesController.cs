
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
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var userNotes = _context.Note_DS()
            .Where(n => n.UserId == userId.Value)
            .ToList();

        return View(userNotes);
    }

    // GET: NOTES/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var note = _context.Note_CT(id);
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
    public async Task<IActionResult> Create([Bind("NoteId,TieuDe,NoiDung")] Note note)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        note.UserId = userId.Value;
        _context.Note_Them(note);
        return RedirectToAction(nameof(Index));
    }

    // GET: NOTES/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var note = _context.Note_CT(id);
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
    public async Task<IActionResult> Edit(int id, [Bind("NoteId,UserId,TieuDe,NoiDung,NguoiDung")] Note note)
    {
        if (note.NoteId == 0)
        {
            note.NoteId = id;
        }
        _context.Note_Sua(note);
        return RedirectToAction(nameof(Index));
    }

    // GET: NOTES/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var note = _context.Note_CT(id);
        if (note == null)
        {
            return NotFound();
        }
        return View(note);
    }

    // POST: NOTES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        _context.Note_Xoa(id);
        return RedirectToAction(nameof(Index));
    }

    private bool NoteExists(int? noteid)
    {
        return _context.Notes.Any(e => e.NoteId == noteid);
    }
}
