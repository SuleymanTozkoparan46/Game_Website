using Game_Website.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Game_Website.Models
{


public class Oyun
{
    [Key]
    public int OyunID { get; set; }

    [Required]
    public string OyunAdi { get; set; }

    public string Kategori { get; set; }

    public string Aciklama { get; set; }

    public string TrailerLink { get; set; }

    // İlişkiler
    public virtual ICollection<OyunResims> Resimler { get; set; }
    public virtual ICollection<OyunLinks> IndirmeLinkleri { get; set; }
    public virtual ICollection<Yorum> Yorumlar { get; set; }
    public virtual ICollection<FavoriOyuns> Favoriler { get; set; }
    }
}