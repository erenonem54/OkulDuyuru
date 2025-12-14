using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OkulDuyuru.Data;
using OkulDuyuru.Models;
using Microsoft.AspNetCore.Mvc;

namespace OkulDuyuru.Pages.Duyurular
{
    public class IndexModel : PageModel
    {

        [BindProperty(SupportsGet = true)]
        public string? q { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? kategori { get; set; }

        private readonly AppDbContext _db;
        public IndexModel(AppDbContext db) => _db = db;

        public List<Duyuru> Liste { get; set; } = new();

        public async Task OnGetAsync()
        {
            var sorgu = _db.Duyurular.AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
                sorgu = sorgu.Where(d => d.Baslik.Contains(q) || d.Icerik.Contains(q));

            if (!string.IsNullOrWhiteSpace(kategori))
                sorgu = sorgu.Where(d => d.Kategori == kategori);

            Liste = await sorgu
                .OrderByDescending(d => d.SabitMi)
                .ThenByDescending(d => d.YayinTarihi)
                .ToListAsync();
        }
    }
}