using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using STAJ1.Models;
using System;
using System.Diagnostics;
using System.Linq;
using ClosedXML.Excel;
using System.IO;

namespace STAJ1.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        // GET - Baþvuru Formu
        public IActionResult Index()
        {
            if (!KullaniciYetkiliMi("BasvuruFormu"))
                return RedirectToAction("YetkiYok", "Home");

            FillSelectLists();
            return View(new Basvurular());
        }

        // POST - Baþvuru Formu
        [HttpPost]
        public IActionResult Index(Basvurular model)
        {
            if (!KullaniciYetkiliMi("BasvuruFormu"))
                return RedirectToAction("YetkiYok", "Home");

            FillSelectLists();

            if (string.IsNullOrEmpty(model.ProjeAdi) ||
                string.IsNullOrEmpty(model.BasvuranBirim) ||
                string.IsNullOrEmpty(model.BasvuruYapilanProje) ||
                string.IsNullOrEmpty(model.BasvuruYapilanTur) ||
                string.IsNullOrEmpty(model.KatilimciTuru) ||
                string.IsNullOrEmpty(model.BasvuruDonemi) ||
                string.IsNullOrEmpty(model.BasvuruDurumu) ||
                model.BasvuruTarihi == null)
            {
                ViewBag.Message = "Lütfen tüm alanlarý doldurun!";
                ViewBag.MessageType = "danger";
                return View(model);
            }

            _context.Basvurulars.Add(model);
            _context.SaveChanges();

            ViewBag.Message = "Baþarýyla kaydedildi!";
            ViewBag.MessageType = "success";

            return View(new Basvurular());
        }

        // Baþvuru Listeleme + Filtreleme
        public IActionResult Basvuru(string ProjeAdi, string BasvuranBirim, string BasvuruYapilanProje,
                                     string BasvuruYapilanTur, string KatilimciTuru, string BasvuruDonemi,
                                     DateTime? BasvuruTarihi, string BasvuruDurumu, DateTime? DurumTarihi,
                                     decimal? HibeTutari)
        {
            if (!KullaniciYetkiliMi("BasvuruIslemleri"))
                return RedirectToAction("YetkiYok", "Home");

            var references = _context.References.Where(r => r.Delete == 0).ToList();

            ViewBag.BirimList = new SelectList(references.Where(r => r.Type == "Baþvuran Birim").Select(r => r.Subtype).Distinct());
            ViewBag.ProjeList = new SelectList(references.Where(r => r.Type == "Baþvuru Yapýlan Proje").Select(r => r.Subtype).Distinct());
            ViewBag.TurList = new SelectList(references.Where(r => r.Type == "Baþvuru Yapýlan Tür").Select(r => r.Subtype).Distinct());
            ViewBag.KatilimciTurList = new SelectList(references.Where(r => r.Type == "Katýlýmcý Türü").Select(r => r.Subtype).Distinct());
            ViewBag.DonemList = new SelectList(references.Where(r => r.Type == "Baþvuru Dönemi").Select(r => r.Subtype).Distinct());
            ViewBag.DurumList = new SelectList(references.Where(r => r.Type == "Baþvuru Durumu").Select(r => r.Subtype).Distinct());

            var query = _context.Basvurulars.AsQueryable();

            if (!string.IsNullOrEmpty(ProjeAdi)) query = query.Where(b => b.ProjeAdi.Contains(ProjeAdi));
            if (!string.IsNullOrEmpty(BasvuranBirim)) query = query.Where(b => b.BasvuranBirim == BasvuranBirim);
            if (!string.IsNullOrEmpty(BasvuruYapilanProje)) query = query.Where(b => b.BasvuruYapilanProje == BasvuruYapilanProje);
            if (!string.IsNullOrEmpty(BasvuruYapilanTur)) query = query.Where(b => b.BasvuruYapilanTur == BasvuruYapilanTur);
            if (!string.IsNullOrEmpty(KatilimciTuru)) query = query.Where(b => b.KatilimciTuru == KatilimciTuru);
            if (!string.IsNullOrEmpty(BasvuruDonemi)) query = query.Where(b => b.BasvuruDonemi == BasvuruDonemi);
            if (HibeTutari.HasValue) query = query.Where(b => b.HibeTutari == HibeTutari.Value);
            if (!string.IsNullOrEmpty(BasvuruDurumu)) query = query.Where(b => b.BasvuruDurumu == BasvuruDurumu);
            if (BasvuruTarihi.HasValue) query = query.Where(b => b.BasvuruTarihi.Value.Date == BasvuruTarihi.Value.Date);
            if (DurumTarihi.HasValue) query = query.Where(b => b.DurumTarihi.Value.Date == DurumTarihi.Value.Date);

            var basvurular = query.ToList();
            return View(basvurular);
        }

        // Filtreli Excel Export
        [HttpGet]
        public IActionResult ExportToExcel(
            string ProjeAdi,
            string BasvuranBirim,
            string BasvuruYapilanProje,
            string BasvuruYapilanTur,
            string KatilimciTuru,
            string BasvuruDonemi,
            string BasvuruDurumu,
            DateTime? BasvuruTarihi,
            DateTime? DurumTarihi,
            decimal? HibeTutari)
        {
            if (!KullaniciYetkiliMi("BasvuruIslemleri"))
                return RedirectToAction("YetkiYok", "Home");

            var query = _context.Basvurulars.AsQueryable();

            if (!string.IsNullOrEmpty(ProjeAdi)) query = query.Where(b => b.ProjeAdi.Contains(ProjeAdi));
            if (!string.IsNullOrEmpty(BasvuranBirim)) query = query.Where(b => b.BasvuranBirim == BasvuranBirim);
            if (!string.IsNullOrEmpty(BasvuruYapilanProje)) query = query.Where(b => b.BasvuruYapilanProje == BasvuruYapilanProje);
            if (!string.IsNullOrEmpty(BasvuruYapilanTur)) query = query.Where(b => b.BasvuruYapilanTur == BasvuruYapilanTur);
            if (!string.IsNullOrEmpty(KatilimciTuru)) query = query.Where(b => b.KatilimciTuru == KatilimciTuru);
            if (!string.IsNullOrEmpty(BasvuruDonemi)) query = query.Where(b => b.BasvuruDonemi == BasvuruDonemi);
            if (!string.IsNullOrEmpty(BasvuruDurumu)) query = query.Where(b => b.BasvuruDurumu == BasvuruDurumu);
            if (BasvuruTarihi.HasValue) query = query.Where(b => b.BasvuruTarihi.Value.Date == BasvuruTarihi.Value.Date);
            if (DurumTarihi.HasValue) query = query.Where(b => b.DurumTarihi.Value.Date == DurumTarihi.Value.Date);
            if (HibeTutari.HasValue) query = query.Where(b => b.HibeTutari == HibeTutari.Value);

            var list = query.ToList();

            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Basvurular");

                ws.Cell(1, 1).Value = "ID";
                ws.Cell(1, 2).Value = "Birim";
                ws.Cell(1, 3).Value = "Proje Adý";
                ws.Cell(1, 4).Value = "Baþvuru Türü";
                ws.Cell(1, 5).Value = "Katýlýmcý Türü";
                ws.Cell(1, 6).Value = "Dönem";
                ws.Cell(1, 7).Value = "Baþvuru Tarihi";
                ws.Cell(1, 8).Value = "Durum";
                ws.Cell(1, 9).Value = "Durum Tarihi";
                ws.Cell(1, 10).Value = "Hibe";

                int row = 2;
                foreach (var item in list)
                {
                    ws.Cell(row, 1).Value = item.Id;
                    ws.Cell(row, 2).Value = item.BasvuranBirim;
                    ws.Cell(row, 3).Value = item.ProjeAdi;
                    ws.Cell(row, 4).Value = item.BasvuruYapilanTur;
                    ws.Cell(row, 5).Value = item.KatilimciTuru;
                    ws.Cell(row, 6).Value = item.BasvuruDonemi;
                    ws.Cell(row, 7).Value = item.BasvuruTarihi?.ToString("dd.MM.yyyy");
                    ws.Cell(row, 8).Value = item.BasvuruDurumu;
                    ws.Cell(row, 9).Value = item.DurumTarihi?.ToString("dd.MM.yyyy");
                    ws.Cell(row, 10).Value = item.HibeTutari;
                    row++;
                }

                ws.Columns().AdjustToContents();

                var stream = new MemoryStream();
                workbook.SaveAs(stream);
                stream.Position = 0;

                string fileName = $"Basvurular_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }

        // Yetkisiz eriþim
        public IActionResult YetkiYok()
        {
            return View();
        }

        // Privacy
        public IActionResult Privacy() => View();

        // Hata
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // SelectList doldurma
        private void FillSelectLists()
        {
            var references = _context.References.Where(r => r.Delete == 0).ToList();

            ViewBag.BirimList = references.Where(r => r.Type == "Baþvuran Birim")
                                          .Select(r => new SelectListItem { Value = r.Subtype, Text = r.Subtype })
                                          .ToList();

            ViewBag.ProjeList = references.Where(r => r.Type == "Baþvuru Yapýlan Proje")
                                          .Select(r => new SelectListItem { Value = r.Subtype, Text = r.Subtype })
                                          .ToList();

            ViewBag.TurList = references.Where(r => r.Type == "Baþvuru Yapýlan Tür")
                                        .Select(r => new SelectListItem { Value = r.Subtype, Text = r.Subtype })
                                        .ToList();

            ViewBag.KatilimciTurList = references.Where(r => r.Type == "Katýlýmcý Türü")
                                                 .Select(r => new SelectListItem { Value = r.Subtype, Text = r.Subtype })
                                                 .ToList();

            ViewBag.DonemList = references.Where(r => r.Type == "Baþvuru Dönemi")
                                          .Select(r => new SelectListItem { Value = r.Subtype, Text = r.Subtype })
                                          .ToList();

            ViewBag.DurumList = references.Where(r => r.Type == "Baþvuru Durumu")
                                          .Select(r => new SelectListItem { Value = r.Subtype, Text = r.Subtype })
                                          .ToList();
        }
    }
}
