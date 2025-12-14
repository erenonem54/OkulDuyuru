using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OkulDuyuru.Data;
using OkulDuyuru.Models;

namespace OkulDuyuru.Pages.Duyurular
{
    public class SilModel : PageModel
    {
        private readonly AppDbContext _db;
        public SilModel(AppDbContext db) => _db = db;

        public Duyuru? Duyuru { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Duyuru = await _db.Duyurular.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id);
            if (Duyuru == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var duyuru = await _db.Duyurular.FindAsync(id);
            if (duyuru == null) return NotFound();

            _db.Duyurular.Remove(duyuru);
            await _db.SaveChangesAsync();

            return RedirectToPage("/Duyurular/Index");
        }
    }
}