using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace STAJ1.Models
{
    public class Kullanicilar
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string KullaniciAdi { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Sifre { get; set; } = string.Empty;

        public int RolId { get; set; }

        // 🔥 ilişki
        [ForeignKey(nameof(RolId))]
        public Rol? Rol { get; set; }
    }
}
