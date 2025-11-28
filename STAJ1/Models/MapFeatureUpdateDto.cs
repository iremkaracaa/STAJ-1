using System.Collections.Generic;
namespace STAJ1.Models
{
    public class MapFeatureUpdateDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string FeatureType { get; set; }
        public List<double[]> Coordinates { get; set; }
    }
}
