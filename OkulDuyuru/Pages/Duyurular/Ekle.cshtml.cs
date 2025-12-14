using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OkulDuyuru.Data;
using OkulDuyuru.Models;

namespace OkulDuyuru.Pages.Duyurular
{
    public class EkleModel : PageModel
    {
        private readonly AppDbContext _db;
        public EkleModel(AppDbContext db) => _db = db;

        [BindProperty]
        public Duyuru Duyuru { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            Duyuru.YayinTarihi = DateTime.Now;
            _db.Duyurular.Add(Duyuru);
            await _db.SaveChangesAsync();

            return RedirectToPage("/Duyurular/Index");
        }
    }
}