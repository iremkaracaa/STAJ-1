using System;

namespace STAJ1.Models
{
    public class MapFeature
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string FeatureType { get; set; }   // Point, Polygon, LineString
        public string Coordinates { get; set; }   // GeoJSON olarak
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

   
}
