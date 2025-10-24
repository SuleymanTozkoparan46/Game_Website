using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Game_Website.Models
{



public class OyunResims
{
    [Key]
    public int ResimID { get; set; }

    [Required]
    public byte[] Resim { get; set; }  // Resmi byte[] olarak tutacağız

    public int OyunID { get; set; }

    [ForeignKey("OyunID")]
    public virtual Oyun Oyun { get; set; }

    [Required]
    [StringLength(50)]
    public string Tip { get; set; } // Örn: "Kapak" veya "İçerik"
}
}