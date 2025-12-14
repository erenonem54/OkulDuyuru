using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OkulDuyuru.Data;
using OkulDuyuru.Models;

namespace OkulDuyuru.Pages.Duyurular
{
    public class DetayModel : PageModel
    {
        private readonly AppDbContext _db;
        public DetayModel(AppDbContext db) => _db = db;

        public Duyuru? Duyuru { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Duyuru = await _db.Duyurular.FirstOrDefaultAsync(d => d.Id == id);
            if (Duyuru == null) return NotFound();

            return Page();
        }
    }
}