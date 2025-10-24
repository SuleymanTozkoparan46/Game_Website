namespace Game_Website.Models
{
    using System.Data.Entity;

    public class Context : DbContext
    {

        public Context() : base("name=OyunDb") { }
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Oyun> Oyunlar { get; set; }
        public DbSet<Yorum> Yorumlar { get; set; }
        public DbSet<FavoriOyuns> FavoriOyunlar { get; set; }
        public DbSet<OyunResims> OyunResimler { get; set; }

        public DbSet<OyunLinks> OyunLinks { get; set; }
    
    }
}
