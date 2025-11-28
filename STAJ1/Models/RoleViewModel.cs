using System.Collections.Generic;

namespace STAJ1.Models
{
    // View tarafına göndereceğimiz model
    public class RoleViewModel
    {
        public List<Kullanicilar> Users { get; set; } = new();  // Kullanıcı listesi
        public List<Rol> Roles { get; set; } = new();           // Roller listesi
        public Dictionary<int, int> RoleCounts { get; set; } = new();

    }
}
