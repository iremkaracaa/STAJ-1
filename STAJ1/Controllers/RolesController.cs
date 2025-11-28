using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using STAJ1.Models;
using System.Linq;

namespace STAJ1.Controllers
{
    public class RolesController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public RolesController(ApplicationDbContext context)
        {
            _context = context;
        }

   
        public IActionResult Index()
        {
            if (!KullaniciYetkiliMi("AdminPaneli"))
                return RedirectToAction("YetkiYok", "Home");

            var roller = _context.Rol.ToList();

            // Veritabanındaki tüm yetkileri topla
            var tumYetkiler = roller
                .Where(r => !string.IsNullOrEmpty(r.Yetkiler))
                .SelectMany(r => r.Yetkiler.Split(','))
                .Distinct()
                .ToList();

            ViewBag.TumYetkiler = tumYetkiler;

            var model = new RoleViewModel
            {
                Users = _context.Kullanicilar.Include(x => x.Rol).ToList(),
                Roles = roller,
                RoleCounts = _context.Kullanicilar
                        .GroupBy(u => u.RolId)
                        .ToDictionary(g => g.Key, g => g.Count()) // g.Key ?? 0 -> SİLİNDİ
            };

            return View(model);
        }

        // ---------------------------------------------------------
        //  ROL DEĞİŞTİR (GET)
        // ---------------------------------------------------------
        [HttpGet]
        public IActionResult RolDegistir(int id)
        {
            if (!KullaniciYetkiliMi("AdminPaneli"))
                return RedirectToAction("YetkiYok", "Home");

            var user = _context.Kullanicilar.Find(id);
            if (user == null)
                return NotFound();

            ViewBag.Roles = _context.Rol.ToList();

            return View(user);
        }

        // ---------------------------------------------------------
        //  ROL DEĞİŞTİR (POST)
        // ---------------------------------------------------------
        [HttpPost]
        public IActionResult RolDegistir(int id, int rolId)
        {
            if (!KullaniciYetkiliMi("AdminPaneli"))
                return RedirectToAction("YetkiYok", "Home");

            var user = _context.Kullanicilar.Find(id);
            if (user == null)
                return NotFound();

            user.RolId = rolId;
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // ---------------------------------------------------------
        //  ROL DÜZENLE
        // ---------------------------------------------------------
        [HttpPost]
        public IActionResult RolDuzenle(int id, string rolAdi, string[] yetkiler)
        {
            if (!KullaniciYetkiliMi("AdminPaneli"))
                return RedirectToAction("YetkiYok", "Home");

            var rol = _context.Rol.Find(id);
            if (rol == null)
                return NotFound();

            rol.RolAdi = rolAdi;
            rol.Yetkiler = string.Join(",", yetkiler);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // ---------------------------------------------------------
        //  YENİ ROL EKLE
        // ---------------------------------------------------------
        [HttpPost]
        public IActionResult YeniRol(string rolAdi, string[] yetkiler)
        {
            if (!KullaniciYetkiliMi("AdminPaneli"))
                return RedirectToAction("YetkiYok", "Home");

            if (string.IsNullOrWhiteSpace(rolAdi))
                return RedirectToAction("Index");

            _context.Rol.Add(new Rol
            {
                RolAdi = rolAdi,
                Yetkiler = string.Join(",", yetkiler)
            });
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
