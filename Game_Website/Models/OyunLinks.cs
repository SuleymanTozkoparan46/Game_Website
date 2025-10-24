using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Game_Website.Models
{


public class OyunLinks
{
    [Key]
    public int LinkID { get; set; }

    [Required]
    public string URL { get; set; }

    [StringLength(50)]
    public string Tip { get; set; } // Örn: "Steam", "Epic", "Direct Download"


        // İlişki
        public int OyunID { get; set; }
    [ForeignKey("OyunID")]
    public virtual Oyun Oyun { get; set; }
}


}