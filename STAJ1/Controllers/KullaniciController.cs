using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using STAJ1.Models;
using System.Linq;
using System.Threading.Tasks;

namespace STAJ1.Controllers
{
    public class KullaniciController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public KullaniciController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Listeleme
        public async Task<IActionResult> Kullanici(string kullaniciAdi, string email)
        {
            if (!KullaniciYetkiliMi("KullaniciIslemleri"))
                return RedirectToAction("YetkiYok", "Home");

            var query = _context.Kullanicilar.AsQueryable();

            if (!string.IsNullOrEmpty(kullaniciAdi))
                query = query.Where(x => x.KullaniciAdi.Contains(kullaniciAdi));

            if (!string.IsNullOrEmpty(email))
                query = query.Where(x => x.Email.Contains(email));

            ViewData["KullaniciAdi"] = kullaniciAdi;
            ViewData["Email"] = email;

            return View(await query.ToListAsync());
        }

        // JSON Detay (Modal için)
        public async Task<IActionResult> Details(int id)
        {
            if (!KullaniciYetkiliMi("KullaniciIslemleri"))
                return RedirectToAction("YetkiYok", "Home");

            var kullanici = await _context.Kullanicilar.FindAsync(id);
            if (kullanici == null)
                return NotFound();

            return Json(new
            {
                id = kullanici.Id,
                kullaniciAdi = kullanici.KullaniciAdi,
                email = kullanici.Email,
                sifre = kullanici.Sifre
            });
        }
        // AJAX ile Yeni Kullanıcı Ekle
        [HttpPost]
        public IActionResult Create(Kullanicilar kullanici)
        {
            if (!KullaniciYetkiliMi("KullaniciIslemleri"))
                return Json(new { success = false, message = "Yetkisiz erişim!" });

            if (ModelState.IsValid)
            {
                // RolId boş veya 0 ise otomatik "Kullanıcı" rolünü ata
                if (kullanici.RolId == 0)
                {
                    kullanici.RolId = 3; // 3 = Kullanıcı rolü
                }

                _context.Kullanicilar.Add(kullanici);
                _context.SaveChanges();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }


        // AJAX ile Düzenleme (Modal)
        [HttpPost]
        public IActionResult EditModal(Kullanicilar kullanici)
        {
            if (!KullaniciYetkiliMi("KullaniciIslemleri"))
                return Json(new { success = false, message = "Yetkisiz erişim!" });

            if (ModelState.IsValid)
            {
                _context.Kullanicilar.Update(kullanici);
                _context.SaveChanges();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        // Silme
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (!KullaniciYetkiliMi("KullaniciIslemleri"))
                return RedirectToAction("YetkiYok", "Home");

            var kullanici = await _context.Kullanicilar.FindAsync(id);
            if (kullanici != null)
            {
                _context.Kullanicilar.Remove(kullanici);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Kullanici));
            }

            return NotFound();
        }
    }
}
