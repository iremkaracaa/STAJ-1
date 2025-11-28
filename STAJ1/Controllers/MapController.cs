﻿﻿﻿﻿using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using STAJ1.Models;
using System.Net.Http;
using System.Threading.Tasks;

namespace STAJ1.Controllers
{
    public class MapController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MapController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Search(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return BadRequest();

            var url = $"https://nominatim.openstreetmap.org/search?format=json&q={Uri.EscapeDataString(q)}";

            using var http = new HttpClient();
            http.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0");

            var json = await http.GetStringAsync(url);
            return Content(json, "application/json");
        }

        [HttpPost]
        public async Task<IActionResult> SaveFeature([FromBody] MapFeatureDto dto)
        {
            var feature = new MapFeature
            {
                Name = dto.Name,
                FeatureType = dto.FeatureType,
                Coordinates = Newtonsoft.Json.JsonConvert.SerializeObject(dto.Coordinates),
                CreatedAt = DateTime.Now
            };

            _context.MapFeatures.Add(feature);
            await _context.SaveChangesAsync();

            return Json(new { success = true, id = feature.Id });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateFeature([FromBody] MapFeatureUpdateDto dto)
        {
            var feature = await _context.MapFeatures.FirstOrDefaultAsync(x => x.Id == dto.Id);
            if (feature == null)
            {
                return NotFound();
            }

            feature.Name = dto.Name;
            feature.FeatureType = dto.FeatureType;
            feature.Coordinates = Newtonsoft.Json.JsonConvert.SerializeObject(dto.Coordinates);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpGet]
        public async Task<IActionResult> GetFeatures()
        {
            var items = await _context.MapFeatures.ToListAsync();
            return Json(items);
        }
        [HttpPost]
        public JsonResult DeleteFeature(int id)
        {
            var item = _context.MapFeatures.FirstOrDefault(x => x.Id == id);
            if (item == null)
                return Json(new { success = false });

            _context.MapFeatures.Remove(item);
            _context.SaveChanges();
            return Json(new { success = true });
        }


    }
}
