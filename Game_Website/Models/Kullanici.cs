using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Game_Website.Models
{
    public class Kullanici
    {
        [Key]
        public int KullaniciID { get; set; }

        [Required, StringLength(50)]
        public string KullaniciAdi { get; set; }

        [Required, StringLength(100)]
        public string Email { get; set; }

        [Required, StringLength(100)]
        public string Sifre { get; set; }

        [Required, StringLength(50)]
        public string Rol { get; set; }

        // İlişkiler
        public virtual ICollection<Yorum> Yorumlar { get; set; }
        public virtual ICollection<FavoriOyuns> FavoriOyunlar { get; set; }
    }
}
