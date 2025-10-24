using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Game_Website.Models
{
    public class FavoriOyuns
    {
        [Key]
        public int FavoriID { get; set; }

        public int KullaniciID { get; set; }
        [ForeignKey("KullaniciID")]
        public virtual Kullanici Kullanici { get; set; }

        public int OyunID { get; set; }
        [ForeignKey("OyunID")]
        public virtual Oyun Oyun { get; set; }
    }
}
