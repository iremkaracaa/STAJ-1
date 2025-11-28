using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STAJ1.Models;
using System.Linq;

namespace STAJ1.Controllers
{
    public class GirisController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GirisController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Giriş Sayfası → Yetki kontrolü yok
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Giris() => View();

        // Giriş İşlemi → Yetki kontrolü yok
        [AllowAnonymous]
        [HttpPost]
        public IActionResult Giris(Kullanicilar model)
        {
            var kullanici = _context.Kullanicilar
                .FirstOrDefault(x => x.KullaniciAdi == model.KullaniciAdi && x.Sifre == model.Sifre);

            if (kullanici != null)
            {
                var rol = _context.Rol.Find(kullanici.RolId);

                HttpContext.Session.SetString("KullaniciId", kullanici.Id.ToString());
                HttpContext.Session.SetString("KullaniciAdi", kullanici.KullaniciAdi);
                HttpContext.Session.SetString("RolAdi", rol.RolAdi);
                HttpContext.Session.SetString("Yetkiler", rol.Yetkiler ?? "");

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Hata = "Kullanıcı adı veya şifre yanlış!";
            return View();
        }

        // Çıkış → Yetki kontrolü yok
        [AllowAnonymous]
        public IActionResult Cikis()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Giris");
        }
    }
}
