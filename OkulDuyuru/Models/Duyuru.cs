using System;
using System.ComponentModel.DataAnnotations;

namespace OkulDuyuru.Models
{
    public class Duyuru
    {
        public int Id { get; set; }

        [Required]
        [StringLength(120)]
        public string Baslik { get; set; } = "";

        [Required]
        [StringLength(4000)]
        public string Icerik { get; set; } = "";

        [StringLength(60)]
        public string? Kategori { get; set; }

        public DateTime YayinTarihi { get; set; } = DateTime.Now;

        public bool SabitMi { get; set; } = false;
    }
}