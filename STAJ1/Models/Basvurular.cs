using System;

namespace STAJ1.Models
{
    public partial class Basvurular
    {
        public int Id { get; set; }
        public string? BasvuranBirim { get; set; }
        public string? ProjeAdi { get; set; }
        public string? BasvuruYapilanProje { get; set; }
        public string? BasvuruYapilanTur { get; set; }
        public string? KatilimciTuru { get; set; }
        public string? BasvuruDonemi { get; set; }
        public DateTime? BasvuruTarihi { get; set; }
        public string? BasvuruDurumu { get; set; }
        public DateTime? DurumTarihi { get; set; }
        public decimal? HibeTutari { get; set; }
    }
}
