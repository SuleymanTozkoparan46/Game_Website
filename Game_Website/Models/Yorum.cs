using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Game_Website.Models
{
    public class Yorum
    {
        [Key]
        public int YorumID { get; set; }

        [Required]
        public string Icerik { get; set; }

        public DateTime Tarih { get; set; } = DateTime.Now;

        // İlişkiler
        public int KullaniciID { get; set; }
        [ForeignKey("KullaniciID")]
        public virtual Kullanici Kullanici { get; set; }

        public int OyunID { get; set; }
        [ForeignKey("OyunID")]
        public virtual Oyun Oyun { get; set; }
    }
}
